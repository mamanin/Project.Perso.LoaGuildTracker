FROM node:24-alpine3.21 AS build
WORKDIR /app
COPY src/WildGrowth.Client/wildgrowth-client/package*.json ./
RUN npm install

COPY src/WildGrowth.Client/wildgrowth-client/. ./
RUN npm run build

FROM nginx:1.29.1-alpine
COPY --from=build /app/nginx.conf /etc/nginx/templates/default.conf.template
COPY --from=build /app/dist /usr/share/nginx/html
COPY --from=build /app/env.sh /docker-entrypoint.d/env.sh
EXPOSE 80
RUN chmod +x /docker-entrypoint.d/env.sh
