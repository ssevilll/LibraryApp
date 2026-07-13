const API = "http://localhost:5156/api";

function getToken() {
    return localStorage.getItem("token");
}

async function request(url, options = {}) {

    options.headers = {
        ...(options.headers || {}),
        Authorization: `Bearer ${getToken()}`
    };

    const response = await fetch(API + url, options);

    if (!response.ok) {
        throw new Error(await response.text());
    }

    if (response.status === 204)
        return null;

    return await response.json();
}

async function getLibraries() {

    return await request("/Library");

}

async function saveLibrary(library) {

    const body = {
        name: library.name,
        location: library.location,
        phoneNumber: library.phoneNumber,
        email: library.email
    };

    if (library.id) {

        await request(`/Library/${library.id}`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(body)
        });

    } else {

        await request("/Library", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(body)
        });

    }
}

async function deleteLibrary(id) {

    await request(`/Library/${id}`, {
        method: "DELETE"
    });

}

window.api = {

    getLibraries,
    saveLibrary,
    deleteLibrary

};