import * as signalR from "@microsoft/signalr";

const list = document.getElementById("messages") as HTMLUListElement;
const userInput = document.getElementById("user") as HTMLInputElement;
const textInput = document.getElementById("text") as HTMLInputElement;
const sendBtn = document.getElementById("send") as HTMLButtonElement;

const connection = new signalR.HubConnectionBuilder()
  .withUrl("http://localhost:5000/chat")
  .withAutomaticReconnect()
  .build();

connection.on("Receive", (user: string, message: string) => {
  const li = document.createElement("li");
  li.textContent = `${user}: ${message}`;
  list.appendChild(li);
});

connection.on("ReceiveSystem", (message: string) => {
  const li = document.createElement("li");
  li.style.color = "gray";
  li.textContent = `[система] ${message}`;
  list.appendChild(li);
});

sendBtn.addEventListener("click", sendText);
textInput.addEventListener("keydown", (e) => {
  if (e.key === "Enter") sendText();
});

async function sendText() {
  if (!textInput.value.trim()) return;
  const user = userInput.value.trim() || "Гость";
  await connection.invoke("Send", user, textInput.value);
  textInput.value = "";
}

await connection.start();