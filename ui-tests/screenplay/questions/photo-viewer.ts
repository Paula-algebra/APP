import { Locator } from '@playwright/test';
import { Actor, BrowseTheWeb, Question } from '../actor';

export class PhotoViewer implements Question<Locator> {
    static onScreen(): PhotoViewer {
        return new PhotoViewer();
    }

    async answeredBy(actor: Actor): Promise<Locator> {
        return BrowseTheWeb.as(actor).getByRole('dialog');
    }
}