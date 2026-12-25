import { appEn } from "./en-app";
import { findEn } from "./en-find";
import { setupEn } from "./en-setup";

export const en = {
  ...appEn,
  ...findEn,
  ...setupEn,
  "language.title": "Language",
  "language.footnote": "Set from your phone. You can change it anytime in Settings.",

  "landing.welcome": "Welcome to",
  "landing.tagline": "Book trusted local specialists, or offer your own services as a specialist.",
  "landing.google": "Continue with Google",
  "landing.apple": "Continue with Apple",
  "landing.phone": "Continue with phone number",
  "landing.legal": "By continuing you agree to our Terms and Privacy Policy.",

  "step.counter": "Step {current} of {total}",
  "common.continue": "Continue",
  "common.back": "Back",
  "common.search": "Search",
  "common.noResults": "No results",
  "common.searchError": "Couldn't load results. Try again.",
  "common.retry": "Try again",

  "phone.title": "Let's get to know you",
  "phone.subtitle": "We'll use this to set up your profile, and text you a code to verify it's you.",
  "phone.nameLabel": "Full name",
  "phone.namePlaceholder": "Your full name",
  "phone.numberLabel": "Phone number",
  "phone.numberPlaceholder": "00 000 0000",
  "phone.countryTitle": "Country code",
  "phone.footnote": "Standard message and data rates may apply.",
  "phone.nameRequired": "Enter your full name.",
  "phone.numberInvalid": "Enter a valid phone number.",

  "verify.title": "Enter the code",
  "verify.subtitle": "We sent a 6-digit code to {phone}.",
  "verify.changeNumber": "Change number",
  "verify.verified": "Code verified",
  "verify.wrongCode": "That code didn't work. Try again.",
  "verify.devHint": "Dev code: 123456",

  "role.title": "How will you use {brand}?",
  "role.subtitle": "You can always change this later in settings.",
  "role.client.title": "I need help with a job",
  "role.client.subtitle": "Find and book local specialists",
  "role.specialist.title": "I'm a specialist",
  "role.specialist.subtitle": "List your services and get booked",

  "location.hint": "Search or move the map to set your address",
  "location.searchPlaceholder": "Search an address",
  "location.searchTitle": "Search results",
  "location.searchTooShort": "Type at least 3 characters.",
  "location.searchCredit": "© OpenStreetMap contributors",
  "location.useCurrent": "Use my current location",
  "location.denied": "Location permission was denied. Search or move the map instead.",
  "location.unavailable": "Couldn't find your location. Search or move the map instead.",
  "location.finding": "Finding the address...",
  "location.noAddress": "No address found here.",
  "location.lookupError": "Couldn't look up this address. Try again.",
  "location.unsupported": "We're not available in this country yet.",
  "location.mapLoadError": "Couldn't load the map. Try again.",
  "location.country": "Country",
  "location.city": "City",
  "location.cityCredit": "City data © {source}, {license}",
  "location.confirmTitle": "Confirm your address",
  "location.confirmSubtitle": "Country and city come from your pin. Add the building or apartment so specialists can find you.",
  "location.address": "Address",
  "location.addressHelp": "Add the building or apartment if it's missing.",
  "location.addressRequired": "Enter your address.",
  "location.privateTitle": "Keep my address private",
  "location.privateSubtitle": "Shared only after you accept a booking.",

  "error.generic": "Something went wrong. Please try again.",
  "error.network": "Can't reach the server. Check your connection and try again.",
  "error.tooManyRequests": "Please wait {seconds}s before trying again.",
  "error.tooManyRequestsGeneric": "You're doing that too often. Wait a moment and try again.",
} as const;

export type StringKey = keyof typeof en;
export type Translations = Record<StringKey, string>;
