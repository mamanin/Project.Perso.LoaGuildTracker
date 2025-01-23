import { useState } from "react";
import { guildService } from "../services/guildService.ts";
import { OnGroupDataMessageArgs, WebPubSubClient } from "@azure/web-pubsub-client";

const usePubSub = () => {
  const [ws, setWs] = useState<WebPubSubClient | null>(null);

  const onConnect = () => {
    console.log("Connected to WebPubSub...");
  }

  const closeWsConnection = () => {
    if (!ws) return;

    console.log("Closing WebPubSub connection...");
    ws.stop();
    setWs(null);
  }

  const connectToGuildTracker = async (guildId: string, onGroupMessage: (e: OnGroupDataMessageArgs) => void) => {
    const result = await guildService.getGuildLiveTrackersConnexion(guildId);

    const client = new WebPubSubClient(result.url);

    client.on("connected", onConnect);
    client.on("group-message", onGroupMessage);

    await client.start();

    if (ws) closeWsConnection();

    setWs(client);
  }

  // useEffect(() => {
  //   console.log("guildId - pageView", guildId, "-", window.location.pathname);
  //
  //   if (!activePages.includes(window.location.pathname) || !guildId) return;

  //   const connectToChannel = async (channel: string) => {
  //     try {
  //       const result = await guildService.getGuildLiveTrackersConnexion(channel);
  //       console.log("result.url", result.url);
  //
  //       const client = new WebPubSubClient(result.url);
  //
  //       client.on("connected", onConnect);
  //
  //       client.on("group-message", (e) => {
  //         const data = e.message.data;
  //         console.log("Message:", e);
  //         console.log("Data:", data);
  //       });
  //
  //       await client.start();
  //
  //       if (ws)
  //         ws.stop();
  //
  //       setWs(client);
  //       console.log("end");
  //     } catch (error) {
  //       console.error("Failed to connect to WebPubSub:", error);
  //     }
  //   };
  //
  //   connectToChannel(guildId);
  //
  //   return () => {
  //     if (ws) {
  //       ws.stop();
  //       setWs(null);
  //     }
  //   };
  // }, [guildId]);

  return {
    connectToGuildTracker,
    closeWsConnection
  }
};

export default usePubSub;
