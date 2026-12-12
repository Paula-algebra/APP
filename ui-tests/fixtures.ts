import { test as base } from '@playwright/test';
import { Actor, BrowseTheWeb } from './screenplay/actor';

type Actors = {
    guest: Actor;
};

export const test = base.extend<Actors>({
    guest: async ({ page }, use) => {
        await use(Actor.named('Guest').whoCan(BrowseTheWeb.using(page)));
    },
});

export { expect } from '@playwright/test';