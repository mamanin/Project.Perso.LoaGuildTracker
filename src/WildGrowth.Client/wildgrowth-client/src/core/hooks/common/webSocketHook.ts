import { useCallback, useState } from "react";
import { OnGroupDataMessageArgs, WebPubSubClient } from "@azure/web-pubsub-client";
import PubSubConnexionModel from "../../models/common/PubSubConnexionModel.ts";

const useWebSocket = () => {
  const [ws, setWs] = useState<WebPubSubClient | undefined>(undefined);
  
  const onConnect = useCallback(() => {
    console.log("Connected to WebPubSub...");
  }, []);

  const closeWsConnection = useCallback(() => {
    if (!ws) return;

    ws.stop();
    setWs(undefined);
  }, [ws]);

  const startConnection = useCallback(async (
    conn: PubSubConnexionModel,
    onGroupMessage: (e: OnGroupDataMessageArgs) => void
  ) => {
    const client = new WebPubSubClient(conn.url);

    client.on("connected", onConnect);
    client.on("group-message", onGroupMessage);

    await client.start();

    if (ws) closeWsConnection();

    setWs(client);
  }, [closeWsConnection, onConnect, ws]);

  return {
    startConnection,
    closeWsConnection
  }
};

export default useWebSocket;
