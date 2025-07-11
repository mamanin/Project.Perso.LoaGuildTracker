import { useCallback, useState } from "react";
import { OnGroupDataMessageArgs, WebPubSubClient } from "@azure/web-pubsub-client";
import PubSubConnexionModel from "../../models/common/PubSubConnexionModel.ts";

const useWebSocket = () => {
  const [, setWs] = useState<WebPubSubClient | undefined>(undefined);

  const onConnect = useCallback(
    () => console.log("Connected to WebPubSub..."),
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

      client.on("connected", onConnect);
      client.on("group-message", onGroupMessage);

      await client.start();

      handleWebSocket(client);
    },
    [onConnect]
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
