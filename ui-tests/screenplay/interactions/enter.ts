import { Locator, Page } from '@playwright/test';
import { Activity, Actor, BrowseTheWeb } from '../actor';

export class Enter implements Activity {
    private constructor(
        private readonly value: string,
        private readonly field: (page: Page) => Locator,
    ) {}

    static theValue(value: string) {
        return {
            into: (field: (page: Page) => Locator) => new Enter(value, field),
        };
    }

    async performAs(actor: Actor): Promise<void> {
        await this.field(BrowseTheWeb.as(actor)).fill(this.value);
    }
}