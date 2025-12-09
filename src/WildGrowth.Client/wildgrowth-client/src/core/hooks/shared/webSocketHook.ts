import {
  type OnConnectedArgs,
  type OnDisconnectedArgs,
  type OnGroupDataMessageArgs,
  WebPubSubClient,
} from '@azure/web-pubsub-client';
import { useState } from 'react';
import type PubSubConnexionModel from '@/core/models/common/pubsub/PubSubConnexionModel.ts';
import consoleUtil from '@/core/utils/consoleUtil.ts';

const useWebSocket = () => {
  const [_, setWs] = useState<WebPubSubClient | undefined>(undefined);

  const onConnected = (e: OnConnectedArgs) =>
    console.log(`Connected to WebPubSub '${consoleUtil.logSecret(e.connectionId)}'`);
  const onDisconnected = (e: OnDisconnectedArgs) =>
    console.log(
      `Disconnected to WebPubSub '${consoleUtil.logSecret(e.connectionId)}', message: '${e.message?.message}'`,
    );

  const handleWebSocket = (client: WebPubSubClient | undefined) =>
    setWs(current => {
      if (current) current.stop();

      return client;
    });

  const startConnection = async (
    conn: PubSubConnexionModel,
    onGroupMessage: (e: OnGroupDataMessageArgs) => void,
  ) => {
    const client = new WebPubSubClient(conn.url);

    client.on('connected', onConnected);
    client.on('group-message', onGroupMessage);
    client.on('disconnected', onDisconnected);

    await client.start();

    handleWebSocket(client);
  };

  const closeConnection = () => handleWebSocket(undefined);

  return {
    closeConnection,
    startConnection,
  };
};

export default useWebSocket;
