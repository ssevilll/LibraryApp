const API_BASE_URL = "http://localhost:5156/api";


function getAccessToken() {
    return document.cookie
        .split("; ")
        .find(row => row.startsWith("AccessToken="))
        ?.split("=")[1];
}


const AI_SUGGESTIONS = [
    {
        icon: "📚",
        text: "Recommend me some interesting fantasy books"
    },
    {
        icon: "⚔️",
        text: "Suggest some exciting adventure books"
    },
    {
        icon: "🌙",
        text: "Find me a dark and mysterious book"
    }
];

const connection = new signalR.HubConnectionBuilder()
    .withUrl("http://localhost:5156/chatHub", {
        accessTokenFactory: () => getAccessToken()
    })
    .withAutomaticReconnect()
    .build();

connection.on("ReceiveMessage", async message => {

    if (activeChatType === "ai") {
        return;
    }

    console.log(
        "User received message:",
        message
    );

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
let activeChatType = null; // "ai" or "librarian"
let AI_HISTORY = []; // Store AI conversation history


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

    const container =
        document.getElementById("threads");

    let html = `
        <div
            class="thread ai-thread ${activeChatType === "ai"
            ? "active"
            : ""
        }"
            data-ai="true">

            <div class="av">
                🤖
            </div>

            <div style="min-width:0;flex:1">

                <div class="nm">
                    AI Assistant
                </div>

                <div class="pv">
                    Ask me anything
                </div>

            </div>

        </div>
    `;

    if (!LIBRARIANS.length) {

        container.innerHTML = html + `
            <div class="p-4 text-muted-2 text-center">
                <div style="font-size:2rem;">💬</div>
                <div class="mt-2">
                    No librarians available.
                </div>
            </div>
        `;

        attachThreadEvents();

        return;
    }

    html += LIBRARIANS.map(librarian => {

        const initials =
            librarian.fullName
                .split(" ")
                .map(x => x[0])
                .slice(0, 2)
                .join("");

        const conversation =
            THREADS.find(
                x =>
                    x.otherUserId ===
                    librarian.userId
            );

        return `
            <div
                class="thread ${conversation?.conversationId === activeId &&
                activeChatType === "librarian"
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

                ? `
                    <span class="un">
                        ${conversation.unreadCount}
                    </span>
                `

                : ""
            }

            </div>
        `;

    }).join("");

    container.innerHTML = html;

    attachThreadEvents();
}


function renderAiWelcome() {

    const messages =
        document.getElementById("messages");

    messages.innerHTML = `

        <div class="ai-welcome">

            <div class="ai-welcome-icon">
                🤖
            </div>

            <h2>
                Hi! I'm your AI Assistant
            </h2>

            <p class="ai-welcome-text">
                I can help you discover books,
                explore genres, learn about authors,
                and find your next great read.
            </p>

            <p class="ai-welcome-question">
                How can I help you today?
            </p>

            <div class="ai-suggestions">

                ${AI_SUGGESTIONS.map(
        suggestion => `

                    <button
                        class="ai-suggestion"
                        data-question="${suggestion.text}">

                        <span class="ai-suggestion-icon">
                            ${suggestion.icon}
                        </span>

                        <span>
                            ${suggestion.text}
                        </span>

                    </button>

                `
    ).join("")}

            </div>

        </div>

    `;


    document
        .querySelectorAll(".ai-suggestion")
        .forEach(button => {

            button.addEventListener(
                "click",
                () => {

                    const question =
                        button.dataset.question;

                    sendAiMessage(question);

                }
            );

        });

}

function attachThreadEvents() {

    document
        .querySelectorAll(".chat-sidebar .thread")
        .forEach(element => {

            element.addEventListener(
                "click",
                async () => {

                    // AI clicked
                    if (
                        element.dataset.ai === "true"
                    ) {

                        openAiChat();

                        return;
                    }

                    // Librarian clicked
                    const librarianId =
                        element.dataset.userId;

                    activeChatType =
                        "librarian";

                    const conversation =
                        THREADS.find(
                            x =>
                                x.otherUserId ===
                                librarianId
                        );

                    if (conversation) {

                        activeId =
                            String(
                                conversation.conversationId
                            );

                        MESSAGES = [];

                        renderLibrarians();

                        await loadMessages(
                            activeId
                        );

                    } else {

                        await createConversation(
                            librarianId
                        );

                    }

                }
            );

        });

}


function openAiChat() {

    activeChatType = "ai";

    activeId = null;

    MESSAGES = [];

    AI_HISTORY = [];


    const header =
        document.getElementById("chatHeader");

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

            🤖

        </div>

        <div>

            <div class="fw-semibold">
                AI Assistant
            </div>

            <div class="small text-muted-2">
                Your library companion
            </div>

        </div>

    `;


    const input =
        document.getElementById("msgInput");

    const button =
        document.getElementById("sendBtn");

    input.disabled = false;

    button.disabled = false;

    input.placeholder =
        "Ask me anything about books...";


    renderAiWelcome();

    renderLibrarians();

    input.focus();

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

    const header =
        document.getElementById("chatHeader");

    if (activeChatType === "ai") {

        openAiChat();

        return;
    }

    const conversation =
        THREADS.find(
            x =>
                String(x.conversationId) ===
                String(activeId)
        );

    if (!conversation) {

        header.innerHTML = `
            <span class="text-muted-2">
                Select a conversation
            </span>
        `;

        document.getElementById("msgInput").disabled =
            true;

        document.getElementById("sendBtn").disabled =
            true;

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

    if (!text)
        return;


    // =========================
    // AI CHAT
    // =========================

    if (activeChatType === "ai") {

        await sendAiMessage(text);

        return;
    }


    // =========================
    // LIBRARIAN CHAT
    // =========================

    if (!activeId)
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

    }
    catch (error) {

        console.error(
            "Failed to send message:",
            error
        );

    }

}

async function sendAiMessage(text) {

    const input =
        document.getElementById("msgInput");

    const messages =
        document.getElementById("messages");


    // Display user's message
    messages.innerHTML += `

        <div class="chat-msg me">

            <div class="bubble">

                ${escapeHtml(text)}

                <div class="time">
                    ${formatMessageTime(new Date())}
                </div>

            </div>

        </div>

    `;

    input.value = "";


    // Show typing indicator
    messages.innerHTML += `

        <div
            class="chat-msg them"
            id="aiTyping">

            <div class="bubble">

                AI is thinking...

            </div>

        </div>

    `;

    messages.scrollTop =
        messages.scrollHeight;


    try {

        const response =
            await fetch(
                `${API_BASE_URL}/AIChat`,
                {
                    method: "POST",

                    headers: {
                        "Content-Type":
                            "application/json"
                    },

                    body: JSON.stringify({

                        message: text,

                        history: AI_HISTORY

                    })

                }
            );


        if (!response.ok) {

            throw new Error(
                `AI request failed: ${response.status}`
            );

        }


        const data =
            await response.json();


        const aiText =
            data.message;


        // Add user's message to history
        AI_HISTORY.push({

            role: "user",

            content: text

        });


        // Add AI's answer to history
        AI_HISTORY.push({

            role: "assistant",

            content: aiText

        });


        const typing =
            document.getElementById(
                "aiTyping"
            );


        if (typing) {

            typing.outerHTML = `

                <div class="chat-msg them">

                    <div class="bubble">

                        ${formatAiMessage(
                aiText
            )}

                        <div class="time">
                            ${formatMessageTime(
                new Date()
            )}
                        </div>

                    </div>

                </div>

            `;

        }

        messages.scrollTop =
            messages.scrollHeight;

    }
    catch (error) {

        console.error(
            "AI chat error:",
            error
        );


        const typing =
            document.getElementById(
                "aiTyping"
            );


        if (typing) {

            typing.innerHTML = `

                <div class="bubble">

                    Sorry, I couldn't connect
                    to the AI assistant.

                </div>

            `;

        }

    }

}


function escapeHtml(text) {

    const div =
        document.createElement("div");

    div.textContent =
        text;

    return div.innerHTML;

}


function formatAiMessage(text) {

    return escapeHtml(text)

        .replace(
            /^### (.*)$/gm,
            "<h4>$1</h4>"
        )

        .replace(
            /\*\*(.*?)\*\*/g,
            "<strong>$1</strong>"
        )

        .replace(
            /\*(.*?)\*/g,
            "<em>$1</em>"
        )

        .replace(
            /\n/g,
            "<br>"
        );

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