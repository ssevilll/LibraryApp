const API_BASE_URL = "http://localhost:5156/api";


function getAccessToken() {
    return document.cookie
        .split("; ")
        .find(row => row.startsWith("AccessToken="))
        ?.split("=")[1];
}

const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5156/chatHub", {
        accessTokenFactory: () => getAccessToken()
    })
    .withAutomaticReconnect()
    .build();

connection.on("ReceiveMessage", async message => {

    console.log("User received message:", message);

    const messageConversationId =
        String(message.conversationId);

    const currentConversationId =
        activeId ? String(activeId) : null;

    // Message belongs to the currently open conversation
    if (
        currentConversationId &&
        messageConversationId === currentConversationId
    ) {

        // Add the real-time message directly
        if (
            !MESSAGES.some(
                x => String(x.id) === String(message.id)
            )
        ) {

            MESSAGES.push(message);

            MESSAGES.sort(
                (a, b) =>
                    new Date(a.sentAt) -
                    new Date(b.sentAt)
            );

            renderMessages();
        }

        // Update sidebar preview without reloading the chat
        const conversation =
            THREADS.find(
                x =>
                    String(x.conversationId) ===
                    messageConversationId
            );

        if (conversation) {

            conversation.lastMessage =
                message.text;

            conversation.lastMessageTime =
                message.sentAt;

            renderLibrarians();
        }

        return;
    }

    // Message belongs to another conversation
    await loadConversations();

});

function renderThreads() {

    const container =
        document.getElementById("threads");

    if (!THREADS.length) {

        container.innerHTML = `
            <div class="p-4 text-muted-2">
                No conversations yet.
            </div>
        `;

        return;
    }

    container.innerHTML = THREADS.map(thread => {

        const initials =
            thread.otherUserName
                .split(" ")
                .map(x => x[0])
                .slice(0, 2)
                .join("");

        return `
            <div
                class="thread ${thread.conversationId === activeId
                ? "active"
                : ""
            }"
                data-id="${thread.conversationId}">

                <div class="av">
                    ${initials}
                </div>

                <div style="min-width:0;flex:1">

                    <div class="nm">
                        ${thread.otherUserName}
                    </div>

                    <div class="pv">

                        ${thread.lastMessage
                ? thread.lastMessage
                : "No messages yet"
            }

                    </div>

                </div>

                ${thread.unreadCount > 0
                ? `
                            <span class="un">
                                ${thread.unreadCount}
                            </span>
                        `
                : ""
            }

            </div>
        `;

    }).join("");

    document
        .querySelectorAll(".chat-sidebar .thread")
        .forEach(element => {

            element.addEventListener(
                "click",
                async function () {

                    activeId =
                        this.dataset.id;

                    MESSAGES = [];

                    renderThreads();

                    await loadMessages(activeId);

                }
            );

        });

}

function getCurrentUserId() {

    const token =
        getAccessToken();

    if (!token)
        return null;

    const payload =
        JSON.parse(
            atob(
                token.split(".")[1]
            )
        );

    return payload[
        "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
    ]
        || payload.sub
        || payload.nameid;

}


function formatMessageTime(value) {

    if (!value)
        return "";

    return new Date(value).toLocaleTimeString(
        [],
        {
            hour: "2-digit",
            minute: "2-digit"
        }
    );

}


async function markAsRead(conversationId) {

    try {

        await fetch(
            `${API_BASE_URL}/Chat/conversations/${conversationId}/read`,
            {
                method: "PUT",

                headers: {
                    "Authorization":
                        `Bearer ${getAccessToken()}`
                }
            }
        );

        const conversation =
            THREADS.find(
                x =>
                    x.conversationId ===
                    conversationId
            );

        if (conversation) {

            conversation.unreadCount = 0;

            renderLibrarians();

        }

    } catch (error) {

        console.error(
            "Error marking messages as read:",
            error
        );

    }

}


let THREADS = [];
let LIBRARIANS = [];
let activeId = null;
let MESSAGES = [];


async function startChatConnection() {

    try {

        await connection.start();

        console.log("Connected to ChatHub");

    } catch (error) {

        console.error(
            "SignalR connection failed:",
            error
        );

        setTimeout(
            startChatConnection,
            5000
        );

    }

}


async function loadConversations() {

    try {

        const response = await fetch(
            `${API_BASE_URL}/Chat/conversations`,
            {
                headers: {
                    Authorization:
                        `Bearer ${getAccessToken()}`
                }
            }
        );

        if (!response.ok)
            return;

        THREADS = await response.json();

        // Refresh only the librarian list
        renderLibrarians();

    } catch (error) {

        console.error(
            "Error loading conversations:",
            error
        );

    }

}

async function loadLibrarians() {

    try {

        const response = await fetch(
            `${API_BASE_URL}/Librarian`,
            {
                method: "GET",
                headers: {
                    "Authorization": `Bearer ${getAccessToken()}`
                }
            }
        );

        if (!response.ok) {

            console.error(
                "Failed to load librarians:",
                response.status
            );

            return;
        }

        LIBRARIANS = await response.json();

        renderLibrarians();

    } catch (error) {

        console.error(
            "Error loading librarians:",
            error
        );

    }

}

function renderLibrarians() {

    const container = document.getElementById("threads");

    if (!LIBRARIANS.length) {

        container.innerHTML = `
        <div class="p-4 text-muted-2 text-center">
            <div style="font-size:2rem;">💬</div>
            <div class="mt-2">
                No librarians available.
            </div>
        </div>
    `;

        return;
    }

    container.innerHTML = LIBRARIANS.map(librarian => {

        const initials = librarian.fullName
            .split(" ")
            .map(x => x[0])
            .slice(0, 2)
            .join("");

        const conversation = THREADS.find(
            x => x.otherUserId === librarian.userId
        );

        return `
            <div
                class="thread ${conversation?.conversationId === activeId
                ? "active"
                : ""
            }"
                data-user-id="${librarian.userId}">

                <div class="av">
                    ${initials}
                </div>

                <div style="min-width:0;flex:1">

                    <div class="nm">
                        ${librarian.fullName}
                    </div>

                    <div class="pv">

                        ${conversation?.lastMessage
            || librarian.libraryName
            || "Start a conversation"
            }

                    </div>

                </div>

                ${conversation &&
                conversation.unreadCount > 0

                ? `<span class="un">
                            ${conversation.unreadCount}
                           </span>`

                : ""
            }

            </div>
        `;

    }).join("");

    document
        .querySelectorAll(".chat-sidebar .thread")
        .forEach(element => {

            element.addEventListener("click", async () => {

                const librarianId =
                    element.dataset.userId;

                const conversation =
                    THREADS.find(
                        x => x.otherUserId === librarianId
                    );

                if (conversation) {

                    activeId =
                        String(conversation.conversationId);

                    renderLibrarians();

                    await loadMessages(activeId);

                } else {

                    await createConversation(librarianId);

                }

            });

        });

}


async function createConversation(librarianId) {

    try {

        const response = await fetch(
            `${API_BASE_URL}/Chat/conversations`,
            {
                method: "POST",

                headers: {
                    "Content-Type": "application/json",
                    "Authorization": `Bearer ${getAccessToken()}`
                },

                body: JSON.stringify({
                    receiverId: librarianId
                })
            }
        );

        if (!response.ok) {

            console.error(
                "Failed to create conversation:",
                response.status
            );

            return;
        }

        const result = await response.json();

        activeId = result.conversationId;

        await loadConversations();

        renderLibrarians();

        await loadMessages(activeId);

    } catch (error) {

        console.error(
            "Error creating conversation:",
            error
        );

    }

}


async function loadMessages(conversationId) {

    const box =
        document.getElementById("messages");

    try {

        box.innerHTML = `
            <div class="text-muted-2 p-4">
                Loading messages...
            </div>
        `;

        const response = await fetch(
            `${API_BASE_URL}/Chat/conversations/${conversationId}`,
            {
                headers: {
                    "Authorization":
                        `Bearer ${getAccessToken()}`
                }
            }
        );

        if (!response.ok) {

            console.error(
                "Failed to load messages:",
                response.status
            );

            return;
        }

        const apiMessages =
            await response.json();

        /*
         * Merge API messages with messages that may have arrived
         * through SignalR while this request was in progress.
         */
        const allMessages = [
            ...MESSAGES,
            ...apiMessages
        ];

        MESSAGES =
            allMessages.filter(
                (message, index, array) =>
                    index === array.findIndex(
                        x =>
                            String(x.id) ===
                            String(message.id)
                    )
            );

        MESSAGES.sort(
            (a, b) =>
                new Date(a.sentAt) -
                new Date(b.sentAt)
        );

        renderActive();

        renderMessages();

        await markAsRead(conversationId);

    }
    catch (error) {

        console.error(
            "Error loading messages:",
            error
        );

    }

}

function renderActive() {

    const conversation =
        THREADS.find(
            x => x.conversationId === activeId
        );

    const header =
        document.getElementById("chatHeader");

    if (!conversation) {

        header.innerHTML = `
            <span class="text-muted-2">
                Select a conversation
            </span>
        `;

        return;
    }

    const initials =
        conversation.otherUserName
            .split(" ")
            .map(x => x[0])
            .slice(0, 2)
            .join("");

    header.innerHTML = `

        <div
            class="av"
            style="
                width:38px;
                height:38px;
                border-radius:50%;
                background:var(--accent);
                color:#fff;
                display:inline-flex;
                align-items:center;
                justify-content:center;
                font-weight:600
            ">

            ${initials}

        </div>

        <div>

            <div class="fw-semibold">
                ${conversation.otherUserName}
            </div>

            <div class="small text-muted-2">
                Librarian
            </div>

        </div>

    `;

    document.getElementById("msgInput").disabled = false;
    document.getElementById("sendBtn").disabled = false;

}

function renderMessages() {

    const box =
        document.getElementById("messages");

    if (!MESSAGES.length) {
        box.innerHTML = `
        <div class="d-flex flex-column align-items-center justify-content-center h-100 text-center">
            <div style="font-size: 2rem;">👋</div>
            <div class="text-muted-2 mt-2">
                No messages yet — say hello.
            </div>
        </div>
    `;

        return;
    }

    box.innerHTML =
        MESSAGES.map(message => {

            const isMine =
                message.senderId === getCurrentUserId();

            return `

                <div
                    class="chat-msg ${isMine
                    ? "me"
                    : "them"
                }">

                    <div class="bubble">

                        ${message.text}

                        <div class="time">

                            ${formatMessageTime(
                    message.sentAt
                )}

                        </div>

                    </div>

                </div>

            `;

        }).join("");

    box.scrollTop =
        box.scrollHeight;

}


async function sendMsg() {

    const input =
        document.getElementById("msgInput");

    const text =
        input.value.trim();

    if (!text || !activeId)
        return;

    try {

        await connection.invoke(
            "SendMessage",
            {
                conversationId: activeId,
                text: text
            }
        );

        input.value = "";

    } catch (error) {

        console.error(
            "Failed to send message:",
            error
        );

    }

}

document
    .getElementById("composer")
    .addEventListener("submit", function (event) {

        event.preventDefault();

        sendMsg();

    });


async function initializeChat() {

    await startChatConnection();

    await loadConversations();

    await loadLibrarians();

}

initializeChat();