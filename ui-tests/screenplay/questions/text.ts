import { Locator } from '@playwright/test';
import { Actor, BrowseTheWeb, Question } from '../actor';

export class Text implements Question<Locator> {
    private constructor(private readonly text: string) {}

    static saying(text: string): Text {
        return new Text(text);
    }

    async answeredBy(actor: Actor): Promise<Locator> {
        return BrowseTheWeb.as(actor).getByText(this.text);
    }
}