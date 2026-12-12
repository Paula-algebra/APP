import { Activity, Actor } from '../actor';
import { Click } from '../interactions/click';
import { Enter } from '../interactions/enter';

export class FilterByAuthor implements Activity {
    private constructor(private readonly author: string) {}

    static named(author: string): FilterByAuthor {
        return new FilterByAuthor(author);
    }

    async performAs(actor: Actor): Promise<void> {
        await actor.attemptsTo(
            Click.on(page => page.getByText('More filters', { exact: true })),
            Enter.theValue(this.author).into(page => page.getByLabel('Author')),
            Click.on(page => page.getByRole('button', { name: 'Search', exact: true })),
        );
    }
}