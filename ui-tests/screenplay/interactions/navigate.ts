import { Activity, Actor, BrowseTheWeb } from '../actor';

export class Navigate implements Activity {
    private constructor(private readonly path: string) {}

    static to(path: string): Navigate {
        return new Navigate(path);
    }

    async performAs(actor: Actor): Promise<void> {
        await BrowseTheWeb.as(actor).goto(this.path);
    }
}