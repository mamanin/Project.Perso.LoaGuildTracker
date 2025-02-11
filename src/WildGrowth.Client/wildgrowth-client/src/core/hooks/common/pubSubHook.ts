import { useState } from "react";
import { guildService } from "../../services/guildService.ts";
import { OnGroupDataMessageArgs, WebPubSubClient } from "@azure/web-pubsub-client";

const usePubSub = () => {
  const [channel, setChannel] = useState<string | undefined>(undefined);
  const [ws, setWs] = useState<WebPubSubClient | undefined>(undefined);

  const onConnect = () => {
    console.log("Connected to WebPubSub...");
  }

  const closeWsConnection = () => {
    if (!ws) return;

    ws.stop();
    setWs(undefined);
  }

  const connectToGuildTracker = async (guildId: string, onGroupMessage: (e: OnGroupDataMessageArgs) => void) => {
    if (channel === guildId) return;

    setChannel(guildId);

    const result = await guildService.getGuildLiveTrackersConnexion(guildId);

    const client = new WebPubSubClient(result.url);

    client.on("connected", onConnect);
    client.on("group-message", onGroupMessage);

    await client.start();

    if (ws) closeWsConnection();

    setWs(client);
  }

  return {
    connectToGuildTracker,
    closeWsConnection
  }
};

export default usePubSub;
