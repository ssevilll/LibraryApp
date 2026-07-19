const chatPane =
    document.getElementById("pane-chat");

if (
    document.getElementById("pane-chat")
) {
    initializeChat();
}

const API_BASE_URL =
    "http://localhost:5156/api";

let THREADS = [];

let MESSAGES = [];

let activeId = null;


let chatInitialized = false;

async function initializeChat() {

    if (chatInitialized)
        return;

    chatInitialized = true;

    await startChatConnection();

    await loadConversations();

}

function getAccessToken() {
    return document.cookie
        .split("; ")
        .find(row =>
            row.startsWith("AccessToken=")
        )
        ?.split("=")[1] || null;
}


const connection =
    new signalR.HubConnectionBuilder()
        .withUrl(
            "http://localhost:5156/chatHub",
            {
                accessTokenFactory: () =>
                    getAccessToken()
            }
        )
        .withAutomaticReconnect()
        .build();



connection.on(
    "ReceiveMessage",
    function (message) {

        console.log(
            "Received message:",
            message
        );

        if (
            message.conversationId ===
            activeId
        ) {

            MESSAGES.push(
                message
            );

            renderMessages();

        }

        const conversation =
            THREADS.find(
                x =>
                    x.conversationId ===
                    message.conversationId
            );

        if (conversation) {

            conversation.lastMessage =
                message.text;

            conversation.lastMessageTime =
                message.sentAt;

            if (
                message.senderId !==
                getCurrentUserId()
                &&
                message.conversationId !==
                activeId
            ) {

                conversation.unreadCount++;

            }

            renderThreads();

        }

    }
);



async function startChatConnection() {

    try {

        await connection.start();

        console.log(
            "Connected to ChatHub"
        );

    }
    catch (error) {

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
                    "Authorization":
                        `Bearer ${getAccessToken()}`
                }
            }
        );

        if (!response.ok) {

            console.error(
                "Failed to load conversations:",
                response.status
            );

            return;
        }

        THREADS =
            await response.json();

        renderThreads();

    }
    catch (error) {

        console.error(
            "Error loading conversations:",
            error
        );

    }

}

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

    container.innerHTML =
        THREADS.map(thread => {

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

                    <div
                        style="
                            min-width:0;
                            flex:1
                        ">

                        <div class="nm">
                            ${thread.otherUserName}
                        </div>

                        <div class="pv">

                            ${thread.lastMessage
                || "No messages yet"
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
        .querySelectorAll(
            ".chat-sidebar .thread"
        )
        .forEach(element => {

            element.addEventListener(
                "click",
                async function () {

                    activeId =
                        this.dataset.id;

                    MESSAGES = [];

                    renderThreads();

                    await loadMessages(
                        activeId
                    );

                }
            );

        });

}


async function loadMessages(
    conversationId
) {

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

        MESSAGES =
            await response.json();

        renderActive();

        await markAsRead(
            conversationId
        );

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
            x =>
                x.conversationId ===
                activeId
        );

    const header =
        document.getElementById(
            "chatHeader"
        );

    if (!conversation) {

        header.innerHTML = `
            <span class="text-muted-2">
                Select a conversation
            </span>
        `;

        document.getElementById(
            "msgInput"
        ).disabled = true;

        document.getElementById(
            "sendBtn"
        ).disabled = true;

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
                Member
            </div>

        </div>

    `;

    renderMessages();

    document.getElementById(
        "msgInput"
    ).disabled = false;

    document.getElementById(
        "sendBtn"
    ).disabled = false;

}


function renderMessages() {

    const box =
        document.getElementById(
            "messages"
        );

    if (!MESSAGES.length) {

        box.innerHTML = `
            <div class="
                d-flex
                flex-column
                align-items-center
                justify-content-center
                h-100
                text-center
            ">

                <div style="font-size:2rem">
                    👋
                </div>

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
                message.senderId ===
                getCurrentUserId();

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

function formatMessageTime(
    value
) {

    if (!value)
        return "";

    return new Date(
        value
    ).toLocaleTimeString(
        [],
        {
            hour: "2-digit",
            minute: "2-digit"
        }
    );

}


async function sendMsg() {

    const input =
        document.getElementById(
            "msgInput"
        );

    const text =
        input.value.trim();

    if (
        !text ||
        !activeId
    )
        return;

    try {

        await connection.invoke(
            "SendMessage",
            {
                conversationId:
                    activeId,

                text:
                    text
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

document
    .getElementById("composer")
    .addEventListener(
        "submit",
        function (event) {

            event.preventDefault();

            sendMsg();

        }
);


async function initializeChat() {

    await startChatConnection();

    await loadConversations();

}

initializeChat();