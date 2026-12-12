import { Locator } from '@playwright/test';
import { Actor, BrowseTheWeb, Question } from '../actor';

export class Heading implements Question<Locator> {
    private constructor(private readonly name: string) {}

    static named(name: string): Heading {
        return new Heading(name);
    }

    async answeredBy(actor: Actor): Promise<Locator> {
        return BrowseTheWeb.as(actor).getByRole('heading', { name: this.name });
    }
}