import { Page } from '@playwright/test';

export interface Activity{
    performAs(actor: Actor): Promise<void>;
}
export interface Question<T> {
    answeredBy(actor: Actor): Promise<T>;
}

export class Actor{
    private readonly abilities: object[] = [];
    constructor(public readonly name: string) {}

    static named(name: string): Actor {
        return new Actor(name);
    }

    whoCan(...abilities: object[]): Actor {
        this.abilities.push(...abilities);
        return this;
    }

    abilityTo<T>(abilityType: new (...args: any[]) => T): T {
        const ability = this.abilities.find(a => a instanceof abilityType);
        if (!ability) {
            throw new Error(`${this.name} does not have the ability ${abilityType.name}`);
        }
        return ability as T;
    }

    async attemptsTo(...activities: Activity[]): Promise<void> {
        for (const activity of activities) {
            await activity.performAs(this);
        }
    }

    asks<T>(question: Question<T>): Promise<T> {
        return question.answeredBy(this);
    }
}

// abilities
export class BrowseTheWeb {
    constructor(public readonly page: Page) {}

    static using(page: Page): BrowseTheWeb {
        return new BrowseTheWeb(page);
    }

    static as(actor: Actor): Page {
        return actor.abilityTo(BrowseTheWeb).page;
    }
}