const API_BASE = "http://localhost:5156/api";
let currentPage = 1;
const pageSize = 12;
let allBooks = [];
let filteredBooks = [];
const activeFilters = {};

document.addEventListener("DOMContentLoaded", async () => {

    await initializeFilters();
    await loadBooks();

    const search = getQueryParameter("search");

    if (search) {
        document.getElementById("q-input").value = search;
        applyFilters();
    }

});

function getQueryParameter(name) {
    return new URLSearchParams(window.location.search).get(name);
}

async function initializeFilters() {
    try {
        // Load genres
        try {
            const genresResponse = await fetch(`${API_BASE}/Genre`);
            const genresResult = await genresResponse.json();
            console.log("Genres Response:", genresResult);
            if (genresResult.data && Array.isArray(genresResult.data)) {
                const genreList = document.getElementById("genre-list");
                if (genreList) {
                    genreList.innerHTML = genresResult.data.map(g => `
                        <div class="form-check">
                            <input class="form-check-input" type="checkbox" id="genre-${g.id}" value="${g.id}" onchange="applyFilters()">
                            <label class="form-check-label" for="genre-${g.id}">${g.name}</label>
                        </div>
                    `).join("");
                }
            }
        } catch (genreError) {
            console.error("Error loading genres:", genreError);
        }

        // Load authors
        try {
            const authorsResponse = await fetch(`${API_BASE}/Authors`);
            const authorsResult = await authorsResponse.json();
            console.log("Authors Response:", authorsResult);
            if (authorsResult.data && Array.isArray(authorsResult.data)) {
                const authorSelect = document.getElementById("f-author");
                if (authorSelect) {
                    // Extract unique authors with their IDs from the first book they authored
                    const authorsMap = new Map();
                    authorsResult.data.forEach(authorData => {
                        if (authorData.books && authorData.books.length > 0) {
                            const firstBook = authorData.books[0];
                            authorsMap.set(firstBook.authorId, authorData.name);
                        }
                    });
                    
                    const authorsHtml = Array.from(authorsMap.entries())
                        .map(([id, name]) => `<option value="${id}">${name}</option>`)
                        .join("");
                    
                    authorSelect.innerHTML = '<option value="">All authors</option>' + authorsHtml;
                    authorSelect.addEventListener("change", applyFilters);
                }
            }
        } catch (authorError) {
            console.error("Error loading authors:", authorError);
        }

        // Load languages
        try {
            const languagesResponse = await fetch(`${API_BASE}/Language`);
            const languagesResult = await languagesResponse.json();
            console.log("Languages Response:", languagesResult);
            if (languagesResult.data && Array.isArray(languagesResult.data)) {
                const langSelect = document.getElementById("f-lang");
                if (langSelect) {
                    langSelect.innerHTML = '<option value="">All</option>' + 
                        languagesResult.data.map(l => `<option value="${l.id}">${l.name}</option>`).join("");
                    langSelect.addEventListener("change", applyFilters);
                }
            }
        } catch (langError) {
            console.error("Error loading languages:", langError);
        }

        // Setup rating slider
        const ratingSlider = document.getElementById("f-rating");
        if (ratingSlider) {
            ratingSlider.addEventListener("input", (e) => {
                document.getElementById("rating-label").textContent = e.target.value == 0 ? "Any" : `${e.target.value}+`;
            });
            ratingSlider.addEventListener("change", applyFilters);
        }

        // Setup availability checkbox
        const availCheckbox = document.getElementById("f-avail");
        if (availCheckbox) {
            availCheckbox.addEventListener("change", applyFilters);
        }

    } catch (e) {
        console.error("Error initializing filters:", e);
    }
}

async function loadBooks() {
    try {
        document.getElementById("book-grid").innerHTML = skeletonGrid(pageSize);
        const response = await fetch(`${API_BASE}/Books`, {
            method: 'GET',
            headers: { 'Content-Type': 'application/json' }
        });

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        const result = await response.json();
        console.log("Books Response:", result);
        
        if (result.success && result.data && Array.isArray(result.data)) {
            allBooks = result.data;
            displayBooks(allBooks);
        } else if (Array.isArray(result.data)) {
            allBooks = result.data;
            displayBooks(allBooks);
        } else {
            document.getElementById("book-grid").innerHTML = emptyState("No books found");
            console.log("Response structure:", result);
        }
    } catch (e) {
        console.error("Error loading books:", e);
        document.getElementById("book-grid").innerHTML = emptyState("Failed to load books");
    }
}

async function applyFilters() {
    try {
        const filterDto = buildFilterDto();
        activeFilters.search = filterDto.search;
        activeFilters.authorId = filterDto.authorId;
        activeFilters.genreIds = filterDto.genreIds;
        activeFilters.languageId = filterDto.languageId;
        activeFilters.minPages = filterDto.minPages;
        activeFilters.maxPages = filterDto.maxPages;
        activeFilters.fromYear = filterDto.fromYear;
        activeFilters.toYear = filterDto.toYear;
        activeFilters.minRating = filterDto.minRating;
        activeFilters.availableNow = filterDto.availableNow;

        document.getElementById("book-grid").innerHTML = skeletonGrid(pageSize);
        
        // Use POST for filter
        const response = await fetch(`${API_BASE}/Books/filter`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(filterDto)
        });

        if (!response.ok) {
            // If filter fails, fall back to client-side filtering
            console.warn("Filter API error, using client-side filtering");
            clientSideFilter(filterDto);
            return;
        }

        const result = await response.json();
        console.log("Filter Response:", result);
        
        if (result.success && result.data && Array.isArray(result.data)) {
            filteredBooks = result.data;
            currentPage = 1;
            displayBooks(filteredBooks);
            displayActiveChips(filterDto);
        } else if (Array.isArray(result.data)) {
            filteredBooks = result.data;
            currentPage = 1;
            displayBooks(filteredBooks);
            displayActiveChips(filterDto);
        } else {
            document.getElementById("book-grid").innerHTML = emptyState("No books match your filters");
        }
    } catch (e) {
        console.error("Error applying filters:", e);
        // Fallback to client-side filtering
        const filterDto = buildFilterDto();
        clientSideFilter(filterDto);
    }
}

function clientSideFilter(filterDto) {
    let results = [...allBooks];

    // Search
    if (filterDto.search) {
        results = results.filter(b =>
            b.title.toLowerCase().includes(filterDto.search.toLowerCase()) ||
            (b.description && b.description.toLowerCase().includes(filterDto.search.toLowerCase()))
        );
    }

    // Author
    if (filterDto.authorId) {
        results = results.filter(b => b.authorId === filterDto.authorId);
    }

    // Genres
    if (filterDto.genreIds && filterDto.genreIds.length > 0) {
        results = results.filter(b =>
            b.genres && b.genres.some(g => filterDto.genreIds.includes(g))
        );
    }

    // Language
    if (filterDto.languageId) {
        results = results.filter(b =>
            b.languages && b.languages.length > 0
        );
    }

    // Page count
    if (filterDto.minPages) {
        results = results.filter(b => b.pageCount >= filterDto.minPages);
    }
    if (filterDto.maxPages) {
        results = results.filter(b => b.pageCount <= filterDto.maxPages);
    }

    // Year
    if (filterDto.fromYear) {
        results = results.filter(b => new Date(b.publishedDate).getFullYear() >= filterDto.fromYear);
    }
    if (filterDto.toYear) {
        results = results.filter(b => new Date(b.publishedDate).getFullYear() <= filterDto.toYear);
    }

    // Rating
    if (filterDto.minRating > 0) {
        results = results.filter(b => b.rating >= filterDto.minRating);
    }

    // Available
    if (filterDto.availableNow) {
        results = results.filter(b => b.inStock);
    }

    filteredBooks = results;
    currentPage = 1;
    displayBooks(filteredBooks);
    displayActiveChips(filterDto);
}

function buildFilterDto() {
    const genres = Array.from(document.querySelectorAll('#genre-list .form-check-input:checked'))
        .map(cb => cb.value);
    
    const authorId = document.getElementById("f-author")?.value;
    const languageId = document.getElementById("f-lang")?.value;
    
    return {
        search: document.getElementById("q-input")?.value || null,
        authorId: authorId && authorId !== "" ? authorId : null,
        genreIds: genres.length > 0 ? genres : null,
        languageId: languageId && languageId !== "" ? languageId : null,
        minPages: parseInt(document.getElementById("f-min-pages")?.value) || null,
        maxPages: parseInt(document.getElementById("f-max-pages")?.value) || null,
        fromYear: parseInt(document.getElementById("f-min-year")?.value) || null,
        toYear: parseInt(document.getElementById("f-max-year")?.value) || null,
        minRating: parseFloat(document.getElementById("f-rating")?.value) || 0,
        availableNow: document.getElementById("f-avail")?.checked || false
    };
}

function displayBooks(books) {
    const grid = document.getElementById("book-grid");
    const start = (currentPage - 1) * pageSize;
    const end = start + pageSize;
    const paginatedBooks = books.slice(start, end);

    if (paginatedBooks.length === 0) {
        grid.innerHTML = emptyState("No books found");
        document.getElementById("pager").innerHTML = "";
        document.getElementById("results-count").textContent = "";
        return;
    }

    // Render books with proper Bootstrap grid columns
    grid.innerHTML = paginatedBooks.map(b => `
        <div class="col-6 col-sm-4 col-md-3 col-lg-3">
            ${bookCard(b)}
        </div>
    `).join("");
    
    displayPagination(books.length, currentPage);
    document.getElementById("results-count").textContent = `Showing ${start + 1}-${Math.min(end, books.length)} of ${books.length} books`;
}

function displayPagination(total, current) {
    const totalPages = Math.ceil(total / pageSize);
    const pager = document.getElementById("pager");
    let html = "";

    if (totalPages <= 1) {
        pager.innerHTML = "";
        return;
    }

    // Previous button
    if (current > 1) {
        html += `<li class="page-item"><button class="page-link" onclick="changePage(${current - 1})">?</button></li>`;
    }

    // Page numbers
    const startPage = Math.max(1, current - 2);
    const endPage = Math.min(totalPages, current + 2);

    if (startPage > 1) {
        html += `<li class="page-item"><button class="page-link" onclick="changePage(1)">1</button></li>`;
        if (startPage > 2) html += `<li class="page-item"><span class="page-link">...</span></li>`;
    }

    for (let i = startPage; i <= endPage; i++) {
        html += `<li class="page-item ${i === current ? 'active' : ''}">
                    <button class="page-link" onclick="changePage(${i})">${i}</button>
                </li>`;
    }

    if (endPage < totalPages) {
        if (endPage < totalPages - 1) html += `<li class="page-item"><span class="page-link">...</span></li>`;
        html += `<li class="page-item"><button class="page-link" onclick="changePage(${totalPages})">${totalPages}</button></li>`;
    }

    // Next button
    if (current < totalPages) {
        html += `<li class="page-item"><button class="page-link" onclick="changePage(${current + 1})">?</button></li>`;
    }

    pager.innerHTML = html;
}

function changePage(page) {
    const totalPages = Math.ceil((filteredBooks.length > 0 ? filteredBooks : allBooks).length / pageSize);
    if (page >= 1 && page <= totalPages) {
        currentPage = page;
        displayBooks(filteredBooks.length > 0 ? filteredBooks : allBooks);
        window.scrollTo({ top: 0, behavior: 'smooth' });
    }
}

function displayActiveChips(filterDto) {
    const chipsContainer = document.getElementById("active-chips");
    const chips = [];

    if (filterDto.search) chips.push(`Search: ${filterDto.search}`);
    if (filterDto.authorId) {
        const authorSelect = document.getElementById("f-author");
        const selectedOption = authorSelect.options[authorSelect.selectedIndex];
        chips.push(`Author: ${selectedOption.text}`);
    }
    if (filterDto.genreIds && filterDto.genreIds.length > 0) {
        filterDto.genreIds.forEach(id => {
            const checkbox = document.getElementById(`genre-${id}`);
            if (checkbox) chips.push(`Genre: ${checkbox.nextElementSibling.textContent}`);
        });
    }
    if (filterDto.languageId) {
        const langSelect = document.getElementById("f-lang");
        const selectedOption = langSelect.options[langSelect.selectedIndex];
        chips.push(`Language: ${selectedOption.text}`);
    }
    if (filterDto.minPages) chips.push(`Min pages: ${filterDto.minPages}`);
    if (filterDto.maxPages) chips.push(`Max pages: ${filterDto.maxPages}`);
    if (filterDto.fromYear) chips.push(`From: ${filterDto.fromYear}`);
    if (filterDto.toYear) chips.push(`To: ${filterDto.toYear}`);
    if (filterDto.minRating > 0) chips.push(`Rating: ${filterDto.minRating}+`);
    if (filterDto.availableNow) chips.push("Available now");

    console.log(filterDto.minRating);

    if (chips.length > 0) {
        chipsContainer.innerHTML = chips.map(chip => 
            `<span class="chip">${chip}</span>`
        ).join("");
    } else {
        chipsContainer.innerHTML = "";
    }
}

function resetFilters() {
    document.getElementById("q-input").value = "";
    document.getElementById("f-author").value = "";
    document.getElementById("f-lang").value = "";
    document.getElementById("f-min-pages").value = "";
    document.getElementById("f-max-pages").value = "";
    document.getElementById("f-min-year").value = "";
    document.getElementById("f-max-year").value = "";
    document.getElementById("f-rating").value = "0";
    document.getElementById("rating-label").textContent = "Any";
    document.getElementById("f-avail").checked = false;
    document.querySelectorAll("#genre-list .form-check-input").forEach(cb => cb.checked = false);
    
    currentPage = 1;
    filteredBooks = [];
    displayBooks(allBooks);
    document.getElementById("active-chips").innerHTML = "";
}

function applyQ(query) {
    if (query.trim()) {
        document.getElementById("q-input").value = query;
        applyFilters();
    }
}



