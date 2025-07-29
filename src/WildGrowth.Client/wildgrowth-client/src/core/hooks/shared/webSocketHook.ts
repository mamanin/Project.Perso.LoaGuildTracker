import PubSubConnexionModel from "@/core/models/common/PubSubConnexionModel.ts";
import { OnConnectedArgs, OnDisconnectedArgs, OnGroupDataMessageArgs, WebPubSubClient } from "@azure/web-pubsub-client";
import { useCallback, useState } from "react";

const useWebSocket = () => {
  const [, setWs] = useState<WebPubSubClient | undefined>(undefined);

  const onConnected = useCallback(
    (e: OnConnectedArgs) => console.log(`Connected to WebPubSub '${e.connectionId}'`),
    []
  );
  const onDisconnected = useCallback(
    (e: OnDisconnectedArgs) => console.log(`Disconnected to WebPubSub '${e.connectionId}', message: '${e.message}'`),
    []
  );

  const handleWebSocket = (client: WebPubSubClient | undefined) =>
    setWs(current => {
      if (current) current.stop();

      return client;
    });

  const startConnection = useCallback(
    async (conn: PubSubConnexionModel, onGroupMessage: (e: OnGroupDataMessageArgs) => void) => {
      const client = new WebPubSubClient(conn.url);

      client.on("connected", onConnected);
      client.on("group-message", onGroupMessage);
      client.on("disconnected", onDisconnected);

      await client.start();

      handleWebSocket(client);
    },
    [onConnected, onDisconnected]
  );

  const closeConnection = useCallback(
    () => handleWebSocket(undefined),
    []
  );

  return {
    startConnection,
    closeConnection
  };
};

export default useWebSocket;
