const API_BASE = "http://localhost:5156/api";

document.addEventListener("DOMContentLoaded", () => {
    loadLocations();
});

async function loadLocations() {
    try {
        const response = await fetch(`${API_BASE}/Library`);

        if (!response.ok)
            throw new Error("Failed to load library locations.");

        const libraries = await response.json();

        const locationsHtml = libraries.map((lib, idx) => `
            <div class="col-md-6 col-lg-3">
                <a href="/site/books.html?libraryId=${lib.id}" class="text-decoration-none">
                    <div class="loc-card h-100" style="transition: transform 0.3s ease, box-shadow 0.3s ease; border-radius: 16px; padding: 24px; background: #fff; border: 1px solid #e5e2d8; cursor: pointer;">
                        <div style="font-size: 2rem; margin-bottom: 12px;">
                            ${['🏛️', '📚', '🎓', '🌳', '🎨'][idx % 5]}
                        </div>
                        <h5 class="mb-2" style="color:var(--ink); font-weight: 600; margin-bottom: 0.5rem;">
                            ${lib.name}
                        </h5>
                        <div class="addr" style="color: #7f9295; font-size: 0.9rem; margin-bottom: 0.5rem;">
                            📍 ${lib.location}
                        </div>
                        <div class="addr" style="color: #7f9295; font-size: 0.9rem; margin-bottom: 1rem;">
                            📞 ${lib.phoneNumber}
                        </div>
                        <div class="mt-3 text-accent" style="color:var(--accent-600); font-weight: 600; font-size: 0.95rem;">
                            View books at this branch →
                        </div>
                    </div>
                </a>
            </div>
        `).join("");

        const mount = document.getElementById("locations-mount");
        if (mount) {
            mount.innerHTML = locationsHtml;
            
            // Add hover effects
            mount.querySelectorAll('.loc-card').forEach(card => {
                card.addEventListener('mouseenter', function() {
                    this.style.transform = 'translateY(-8px)';
                    this.style.boxShadow = '0 12px 32px rgba(0, 0, 0, 0.12)';
                });
                card.addEventListener('mouseleave', function() {
                    this.style.transform = 'translateY(0)';
                    this.style.boxShadow = 'none';
                });
            });
        }
    }
    catch (e) {
        console.error("Error loading locations:", e);
        const mount = document.getElementById("locations-mount");
        if (mount) {
            mount.innerHTML = `<div class="col-12 text-center text-muted-2">Unable to load library locations</div>`;
        }
    }
}

