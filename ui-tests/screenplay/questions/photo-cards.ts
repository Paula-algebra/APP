import {Locator} from "@playwright/test";
import {Actor, BrowseTheWeb, Question} from "../actor";


export class PhotoCards implements Question<Locator> {
    static inGallery(): PhotoCards {
        return new PhotoCards();
    }

    async answeredBy(actor: Actor): Promise<Locator> {
        return BrowseTheWeb.as(actor).getByTestId('photo-card');
    }
}