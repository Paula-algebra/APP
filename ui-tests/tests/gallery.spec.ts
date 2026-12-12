import {test, expect} from "../fixtures";
import {Navigate} from "../screenplay/interactions/navigate";
import {Heading} from "../screenplay/questions/heading";
import {PhotoCards} from "../screenplay/questions/photo-cards";
import {Click} from "../screenplay/interactions/click";
import {PhotoViewer} from "../screenplay/questions/photo-viewer";
import {SearchByHashtag} from "../screenplay/tasks/search-by-hashtag";
import {Text} from "../screenplay/questions/text";
import {FilterByAuthor} from "../screenplay/tasks/filter-by-author";

test('Open the gallery', async ({guest}) => {
    // action
    await guest.attemptsTo(Navigate.to('/'));
    // check
    await expect(await guest.asks(Heading.named('Gallery'))).toBeVisible();
});

test('Gallery shows 10 photos by default', async ({guest}) => {
    // action
    await guest.attemptsTo(Navigate.to('/'));
    // check
    await expect(await guest.asks(PhotoCards.inGallery())).toHaveCount(10);
});

test('Clicking a thumbnail opens the photo viewer', async ({guest}) => {
    await guest.attemptsTo(
        Navigate.to('/'),
        Click.on(page => page.getByRole('button', {name: /^Open photo by/}).first()),
    );

    const viewer = await guest.asks(PhotoViewer.onScreen());
    await expect(viewer).toBeVisible();
    await expect(viewer.getByRole('img')).toBeVisible();
});

test('Searching an unknown hashtag shows no photos', async ({guest}) => {
    await guest.attemptsTo(
        Navigate.to('/'),
        SearchByHashtag.for('nosuchtag12345'),
    );

    await expect(await guest.asks(Text.saying('No photos found'))).toBeVisible();
    await expect(await guest.asks(PhotoCards.inGallery())).toHaveCount(0);
});

test('Filtering by author shows only their photos', async ({guest}) => {
    await guest.attemptsTo(
        Navigate.to('/'),
        FilterByAuthor.named('test@pro.com'),
    );

    const photoCards = await guest.asks(PhotoCards.inGallery());
    await expect(photoCards).toHaveCount(4);
    await expect(photoCards.filter({hasNotText: 'test@pro.com'})).toHaveCount(0);
});