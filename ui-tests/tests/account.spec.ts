import {test, expect} from "../fixtures";
import {Navigate} from "../screenplay/interactions/navigate";
import {Heading} from "../screenplay/questions/heading";

test('Guest is sent to log in when opening Upload', async ({guest}) => {
    await guest.attemptsTo(Navigate.to('/Photo/Upload'));

    await expect(await guest.asks(Heading.named('Log in'))).toBeVisible();
});