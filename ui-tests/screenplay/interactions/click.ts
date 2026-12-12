import { Locator, Page } from '@playwright/test';
import { Activity, Actor, BrowseTheWeb } from '../actor';

export class Click implements Activity {
    private constructor(private readonly target: (page: Page) => Locator) {}

    static on(target: (page: Page) => Locator): Click {
        return new Click(target);
    }

    async performAs(actor: Actor): Promise<void> {
        await this.target(BrowseTheWeb.as(actor)).click();
    }
}