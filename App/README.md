# WorkHarbor app

Expo (React Native + TypeScript) app, run in Expo Go.

1. `npm install` (also generates the map runtime, `lib/map-runtime/*.generated.ts`; re-run with `npm run generate:map`)
2. Copy `.env.example` to `.env` and set `EXPO_PUBLIC_API_URL` to this PC's LAN IP and the API port
   (the phone cannot reach `localhost`). Keep `EXPO_PUBLIC_AUTH_MODE=mock`.
   Optionally set `EXPO_PUBLIC_MAP_STYLE_URL` to a MapLibre style URL (default: OpenFreeMap liberty).
3. `npx expo start`, scan the QR code with Expo Go.

Checks: `npm run lint`, `npm run typecheck`, `npm test`, `npm run test:coverage` (fails below the thresholds in `package.json`).

Dev sign-in: phone OTP code is always `123456`; Google/Apple buttons create a fresh mock account on every tap.
