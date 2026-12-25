import type { ProfileSteps } from "./specialist-api";

export const setupSteps = ["about", "services", "payments", "hours", "notifications", "publish"] as const;

export type SetupStep = (typeof setupSteps)[number];

export type RequiredStep = "name" | "description" | "services" | "payMethods";

const stepOfRequirement: Record<RequiredStep, SetupStep> = {
  name: "about",
  description: "about",
  services: "services",
  payMethods: "payments",
};

export function stepHref(step: SetupStep, edit = false) {
  return edit ? (`/setup/${step}?mode=edit` as const) : (`/setup/${step}` as const);
}

export function requirementHref(requirement: RequiredStep) {
  return stepHref(stepOfRequirement[requirement], true);
}

export function missingForGoLive(steps: ProfileSteps): RequiredStep[] {
  const required: readonly RequiredStep[] = ["name", "description", "services", "payMethods"];
  return required.filter((requirement) => !steps[requirement]);
}

// Notifications have no "done" flag, so resuming never lands on them.
export function resumeStep(steps: ProfileSteps): SetupStep {
  const [missing] = missingForGoLive(steps);
  if (missing) return stepOfRequirement[missing];
  return steps.availability ? "publish" : "hours";
}
