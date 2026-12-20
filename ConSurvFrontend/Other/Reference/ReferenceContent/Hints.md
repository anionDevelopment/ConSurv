# Hints

## Requirements

The following tools from the [tools-list](https://github.com/anionDev/ScriptCollection/blob/main/ScriptCollection/Other/Reference/ReferenceContent/Articles/RequirementsForCommonProjectStructure.md#Tools) are required to build this code-unit:

- `cyclonedx-npm`
- `docfx`
- `docker` (required by the visual-regression-tests)
- `git`
- `gitversion`
- `ng`
- `npm`
- `openapi-generator-cli`
- `python`
- `reportgenerator`
- `scriptcollection`

## IDE

The recommended IDE for this codeunit is [Visual Studio Code](https://code.visualstudio.com/).

Start the project using `task RunFrontend` (or shorter: `task rf`).
This starts the project technically without an attached debugger.
You can use the developer-tools of your browser to debug the webapplication.
Alternatively you can run the frontend not using the `RunFrontend`-button but with the debug-button of your frontend-IDE instead.

## Unit-tests

The unit-tests are the `*.spec.ts`-files next to the sourcecode. They are executed by the angular unit-test-builder (`@angular/build:unit-test`) with [Vitest](https://vitest.dev/) as test-runner, which replaced Karma and Jasmine.

Things to know:

- The tests run in `jsdom` and not in a real browser, so no browser has to be installed on the build-host. A testcase which needs a real browser-feature (for example `MediaSource`) does not belong here but into the visual-regression-tests.
- The globals of Vitest are enabled by the builder, so `describe`, `it` and `expect` do not have to be imported. The matchers are the ones of Vitest and not the ones of Jasmine, which means for example `expect(x).toBe(true)` instead of `expect(x).toBeTrue()`.
- `vitest-base.config.ts` exists for exactly one reason: the builder does not offer an option for the output-folder of the coverage-report, and the build-pipeline expects the cobertura-file at `Other/Artifacts/TestCoverage`. The coverage-provider configured there has to stay `istanbul`, because that provider writes the cobertura-file with the same library Karma used before and therefore with the structure the pipeline reads.
- Each configuration of the test-target builds against the build-configuration of the same name plus the build-configuration `Test`, so `npm run test-Development` tests the application with `environment.Development.ts`.
- The build-configuration `Test` exists only to set `aot: false`, and removing it breaks the testcases. The reason is not obvious: with ahead-of-time-compilation the bundler replaces `ngJitMode` by `false`, which drops the `ɵɵsetNgModuleScope`-calls from the bundle. An NgModule then has no declarations and no exports at runtime, so `TestBed.configureTestingModule({imports: [SomeModule]})` can not resolve the components that module exports and every element of them is reported as unknown (`NG0304`). Karma compiled the testcases just-in-time (its builder-option `aot` defaults to `false`), which is what this configuration restores.

## Visual-regression-tests

Besides the unit-tests this codeunit contains visual-regression-tests which are implemented with [Playwright](https://playwright.dev/).
They open a page, take a screenshot of it and compare it with a baseline-screenshot.
The testcases are located in `e2e`, the configuration is located in `playwright.config.ts` and the baseline-screenshots are located in `Other/Resources/VisualRegressionBaselines`.

Things to know:

- The tests always run in a Linux-container and never directly on the host, see below.
- They are executed by `Other/QualityCheck/RunTestcases.py`, which means they are part of the build-script and of the pipeline.
- Playwright starts the application itself (using `npm run start`) inside that container.
- Every testcase is executed once per browser (`chromium`, `firefox` and `webkit`). The browser-loop is done by Playwright, so a testcase has to be written only once.
- A screenshot may differ from its baseline by a few pixels (the exact amount is documented in `playwright.config.ts`), because the rendering of a page is not bit-identical between two runs.
- Elements whose content changes without a change of the layout (for example the footer, which contains the version) are masked, otherwise every release would invalidate all baseline-screenshots.

### Why the tests run in a container

The rendering of a page depends on the operating-system: font-rendering and antialiasing, the available fonts and the rendering of form-controls and scrollbars differ between Windows, Linux and macOS.
The resulting difference is far bigger than the tolerance of the comparison, so a baseline-screenshot which was generated on one operating-system can not be compared with a screenshot which was generated on another one.

Therefore the tests are always executed in the playwright-container, which is a defined Linux-environment.
This way only one set of baseline-screenshots exists (`Other/Resources/VisualRegressionBaselines/<browser>/linux`) and a developer gets the same result as the pipeline.

The used image is defined in `.ScriptCollection/OCIImages/ImageDefinition.csv` of the repository, like the images of all other tools which are used by the build, and it is pulled automatically.
Its tag contains the playwright-version, which has to be the same version as the one of the `@playwright/test`-package in `package.json`, because the image contains the browsers of exactly that version.
The scripts check this and abort with a corresponding message if the versions do not match, so both have to be updated together.

The container installs the dependencies into an own volume instead of using the `node_modules`-folder of the codeunit, because that folder can contain packages which were installed for another operating-system.
The volume is reused, so only the first run is slow.

### Updating the baseline-screenshots

After an intended change of the user-interface the baseline-screenshots have to be regenerated by running `task UpdateVisualRegressionBaselines` (or shorter: `task uvrb`) in the repository-folder.
This runs the same container and therefore produces the same screenshots the pipeline compares against.
The codeunits do not have to be built before: the command generates the files which the application requires but which are not committed (for example `src/app/static/CodeUnitCommitId.ts`) itself, so it also works in a fresh clone.
For that it runs the common tasks of ScriptCollection, which refuse to run on the `main`-branch while the repository has uncommitted changes, so the command has to be run on a working-branch.
The regenerated screenshots have to be reviewed before committing them, because this command accepts every change of the user-interface as the new expected state.

### Adding a testcase for another page

Step 1:

Create a file `e2e/<page>.spec.ts` which uses the existing helper-function.
Everything which is relevant for the comparison (tolerance, viewport, masked elements, browsers) is already defined centrally, so the testcase itself only names the route and the name of the baseline-screenshot:

```typescript
import { test } from '@playwright/test';
import { expectPageToLookLikeBaseline } from './support/VisualRegression';

test.describe('<page>', () => {
    test('looks like the baseline-screenshot', async ({ page }) => {
        await expectPageToLookLikeBaseline(page, '/<route>', '<name-of-the-baseline-screenshot>');
    });
});
```

The name of the baseline-screenshot has to be unique within the whole codeunit, because all baseline-screenshots of one browser are stored in one folder.
Do not add a loop over the browsers: the testcase is executed once per browser automatically.

Step 2:

Generate the baseline-screenshots of the new testcase by running `task UpdateVisualRegressionBaselines` (or shorter: `task uvrb`) in the repository-folder.
This creates one screenshot per browser in `Other/Resources/VisualRegressionBaselines/<browser>/linux`.

Step 3:

Check with `git status` that only the expected new screenshots were added and look at them to verify that they show the page in the expected state.
The command regenerates all baseline-screenshots, so a modification of an already existing screenshot means that the user-interface of another page has changed too.

Step 4:

Verify the new testcase by running `python RunTestcases.py` in `Other/QualityCheck`; it now has to pass in every browser.

### Testing a page which is only reachable after a login

The tests run without a backend, so a page behind the authentication-check-guard cannot simply be opened.
Instead the login is simulated: `e2e/support/AuthenticatedSession.ts` puts an access-token into the session-storage and answers the requests which the authentication-check performs with fixed responses.
A testcase for such a page therefore only needs one additional line:

```typescript
import { test } from '@playwright/test';
import { expectPageToLookLikeBaseline } from './support/VisualRegression';
import { simulateLoggedInUser } from './support/AuthenticatedSession';

test.describe('<page>', () => {
    test('looks like the baseline-screenshot', async ({ page }) => {
        await simulateLoggedInUser(page);
        await expectPageToLookLikeBaseline(page, '/<route>', '<name-of-the-baseline-screenshot>');
    });
});
```

`e2e/UserSettingsPage.spec.ts` is an example for this.

The simulated user is an administrator and its name and id are fixed, because they are displayed in the user-interface and would otherwise change the screenshot.
A page which displays business-data (for example the list of the cameras) additionally needs the requests of that page to be answered, otherwise it is rendered empty.
Answering them with fixed data is intended: it makes the screenshot independent of the content of a database.
Keep in mind that these tests therefore verify the user-interface only and not the interaction with the backend.
