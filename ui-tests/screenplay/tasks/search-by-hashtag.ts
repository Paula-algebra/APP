import { Activity, Actor } from '../actor';
import { Enter } from '../interactions/enter';
import { Click } from '../interactions/click';

export class SearchByHashtag implements Activity {
    private constructor(private readonly hashtag: string) {}

    static for(hashtag: string): SearchByHashtag {
        return new SearchByHashtag(hashtag);
    }

    async performAs(actor: Actor): Promise<void> {
        await actor.attemptsTo(
            Enter.theValue(this.hashtag).into(page => page.getByLabel('Hashtags')),
            Click.on(page => page.getByRole('button', { name: 'Search', exact: true })),
        );
    }
}