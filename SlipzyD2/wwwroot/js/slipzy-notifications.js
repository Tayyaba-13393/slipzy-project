
////"use strict";

////const connection = new signalR.HubConnectionBuilder()
////    .withUrl("/hubs/notifications")
////    .withAutomaticReconnect()
////    .build();

////connection.on("ReceiveNotification", function (notification) {
////    const title = document.getElementById("slipzyToastTitle");
////    const message = document.getElementById("slipzyToastMessage");
////    const toastElement = document.getElementById("slipzyToast");

////    if (!title || !message || !toastElement) return;

////    title.textContent = notification.title || "Slipzy";
////    message.textContent = notification.message || "";

////    bootstrap.Toast.getOrCreateInstance(toastElement).show();
////});

////async function startConnection() {
////    try {
////        await connection.start();
////        console.log("Slipzy notifications connected.");
////    }
////    catch (error) {
////        console.error("SignalR connection failed:", error);
////        setTimeout(startConnection, 5000);
////    }
////}

////startConnection();

//"use strict";

//const connection = new signalR.HubConnectionBuilder()
//    .withUrl("/hubs/notifications")
//    .withAutomaticReconnect()
//    .build();

//connection.on("ReceiveNotification", function (notification) {
//    const title = document.getElementById("slipzyToastTitle");
//    const message = document.getElementById("slipzyToastMessage");
//    const toastElement = document.getElementById("slipzyToast");

//    if (!title || !message || !toastElement) return;

//    title.textContent = notification.title || "Slipzy";
//    message.textContent = notification.message || "";

//    bootstrap.Toast.getOrCreateInstance(toastElement).show();
//});

//async function startConnection() {
//    try {
//        await connection.start();

//        console.log("Slipzy notifications connected.");

//        await connection.invoke("CheckWarrantyNotifications");
//    }
//    catch (error) {
//        console.error("Notification connection error:", error);
//        setTimeout(startConnection, 5000);
//    }
//}

//startConnection();

"use strict";

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/notifications")
    .withAutomaticReconnect()
    .build();

connection.on("ReceiveNotification", function (notification) {

    console.log("NOTIFICATION RECEIVED:", notification);

    const title = document.getElementById("slipzyToastTitle");
    const message = document.getElementById("slipzyToastMessage");
    const toastElement = document.getElementById("slipzyToast");

    if (!title || !message || !toastElement) {
        console.error("Toast HTML elements not found!");
        return;
    }

    title.textContent = notification.title || "Slipzy";
    message.textContent = notification.message || "";

    bootstrap.Toast.getOrCreateInstance(toastElement).show();
});

async function startConnection() {
    try {
        await connection.start();

        console.log("Slipzy notifications connected.");

        await connection.invoke("CheckWarrantyNotifications");

        console.log("Warranty check requested.");

    } catch (error) {
        console.error("SignalR error:", error);
        setTimeout(startConnection, 5000);
    }
}

startConnection();
