FROM node:24-slim
ENV NODE_ENV=production
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci --omit=dev --ignore-scripts
COPY src ./src
# Sessão do WhatsApp: montar como volume para não pedir QR code a cada deploy
RUN mkdir -p /app/auth && chown node:node /app/auth
VOLUME ["/app/auth"]
ENV WHATSAPP_AUTH_DIR=/app/auth
USER node
CMD ["node", "src/index.ts"]
