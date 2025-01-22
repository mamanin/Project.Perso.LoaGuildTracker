// import { useEffect, useState } from "react";
// import { useSelector } from "react-redux";
// import { RootState } from "../stores/store.ts";
// import { guildService } from "../services/guildService.ts";
// import routesConfig from "../configs/routesConfig.ts";
//
// const usePubSub = () => {
//   const activePages = [`/${routesConfig.APP.BASE}/${routesConfig.APP.TRACKER}`];
//   const { guildId } = useSelector((state: RootState) => state.guildState);
//   const [ws, setWs] = useState<WebSocket | null>(null);
//
//   const connectToWebSocket = async (channel: string) => {
//     try {
//       const result = await guildService.getGuildLiveTrackersConnexion(channel)
//
//       console.log("result.url", result.url);
//
//       const socket = new WebSocket(result.url);
//
//       socket.onopen = () => {
//         console.log(`WebSocket connected to channel: ${channel}`);
//         socket.send(JSON.stringify({ type: "joinGroup", group: channel }));
//       };
//
//       socket.onmessage = (event) => {
//         const message = event.data;
//         console.log("Received message:", message);
//       };
//
//       socket.onclose = () => console.log("WebSocket connection closed.");
//       socket.onerror = (error) => console.error("WebSocket error:", error);
//
//       if (ws) {
//         console.log("Closing previous WebSocket connection.");
//         ws.close();
//       }
//
//       setWs(socket);
//     } catch (error) {
//       console.error("Failed to connect to WebPubSub:", error);
//     }
//   };
//
//   useEffect(() => {
//     console.log("guildId", guildId);
//     console.log("pageView", window.location.pathname);
//
//     if (!activePages.includes(window.location.pathname) || !guildId) return;
//
//     const connectToChannel = async (channel: string) => {
//       try {
//         const result = await guildService.getGuildLiveTrackersConnexion(channel)
//
//         console.log("result.url", result.url);
//
//         const socket = new WebSocket(result.url);
//
//         socket.onopen = () => {
//           console.log(`WebSocket connected to channel: ${channel}`);
//           socket.send(JSON.stringify({ type: "joinGroup", group: channel }));
//         };
//
//         socket.onmessage = (event) => {
//           const message = event.data;
//           console.log("Received message:", message);
//         };
//
//         socket.onclose = () => console.log("WebSocket connection closed.");
//         socket.onerror = (error) => console.error("WebSocket error:", error);
//
//         if (ws) {
//           console.log("Closing previous WebSocket connection.");
//           ws.close();
//         }
//
//         setWs(socket);
//       } catch (error) {
//         console.error("Failed to connect to WebPubSub:", error);
//       }
//     };
//
//     console.log("connectToChannel", guildId);
//     connectToChannel(guildId);
//
//     return () => {
//       if (ws) {
//         console.log("Closing previous WebSocket connection.");
//         ws.close();
//       }
//     };
//   }, [guildId]);
//
//   return {
//     connectToWebSocket,
//     closeWebSocket
//   }
// };
//
// export default usePubSub;
