import { Page, Locator } from '@playwright/test';

export class BasePage {
  protected page: Page;

  constructor(page: Page) {
    this.page = page;
  }

  /**
   * Navigate to a specific URL
   */
  async goto(path: string) {
    await this.page.goto(path);
    await this.page.waitForLoadState('networkidle');
  }

  /**
   * Wait for element to be visible
   */
  async waitForElement(locator: Locator, timeout: number = 10000) {
    await locator.waitFor({ state: 'visible', timeout });
  }

  /**
   * Click element with automatic waiting
   */
  async clickElement(locator: Locator) {
    await this.waitForElement(locator);
    await locator.click();
  }

  /**
   * Fill input field
   */
  async fillInput(locator: Locator, text: string) {
    await this.waitForElement(locator);
    await locator.fill(text);
  }

  /**
   * Get text content
   */
  async getTextContent(locator: Locator): Promise<string> {
    await this.waitForElement(locator);
    return await locator.textContent() || '';
  }

  /**
   * Check if element is visible
   */
  async isVisible(locator: Locator): Promise<boolean> {
    try {
      await locator.waitFor({ state: 'visible', timeout: 5000 });
      return true;
    } catch {
      return false;
    }
  }

  /**
   * Take screenshot
   */
  async takeScreenshot(name: string) {
    await this.page.screenshot({ path: `screenshots/${name}.png`, fullPage: true });
  }

  /**
   * Wait for navigation
   */
  async waitForNavigation(urlPattern?: string) {
    if (urlPattern) {
      await this.page.waitForURL(urlPattern);
    }
    await this.page.waitForLoadState('networkidle');
  }

async enterDateField(locator: Locator, text: string) {

    await locator.waitFor({ state: 'visible' });
    await locator.click();
    await locator.press('Control+A');
    await locator.press('Backspace');
    await locator.type(text, { delay: 30 });
    await locator.blur();
}

async findAndSelectDropdownValue(value : string) {
  const lastElement = "//div[contains(@class,'menuable__content__active')]/div/div/div/div";
  const xpathValue = `//div[contains(@class,'fixed menuable__content__active')]/div/div/div/div[contains(text(),'${value}')]/../..`;
  while (true) {
    const lenCount = await this.page.locator(`xpath=${lastElement}`).count();
    const elementCount = await this.page.locator(`xpath=${xpathValue}`).count();
    if (elementCount === 1) {
      await this.page.locator(`xpath=${xpathValue}`).scrollIntoViewIfNeeded();
      break;
    } else {
      await this.page.locator(`xpath=(${lastElement})[${lenCount}]`).scrollIntoViewIfNeeded();
      await this.page.waitForTimeout(300);
      const lenAfter = await this.page.locator(`xpath=${lastElement}`).count();
      if (lenCount === lenAfter) {
        if (elementCount !== 1) {
          console.info(`Dropdown element not found with value: ${value}`);
          return false;
        }
        break;
      }  
    }
  }
  await this.page.locator(`xpath=${xpathValue}`).click();
  console.info(`Dropdown option clicked with value: ${value}`);
}

  /**
   * Wait for network to be idle (no network activity for 500ms)
   * Replaces arbitrary waitForTimeout calls after network operations
   */
  async waitForNetworkIdle(timeout: number = 10000): Promise<void> {
    await this.page.waitForLoadState('networkidle', { timeout });
  }

  /**
   * Wait for a specific API response
   * Use this when you need to ensure a backend operation completes
   */
  async waitForApiResponse(urlPattern: string | RegExp, timeout: number = 15000): Promise<void> {
    await this.page.waitForResponse(
      resp => {
        const url = resp.url();
        const matches = typeof urlPattern === 'string'
          ? url.includes(urlPattern)
          : urlPattern.test(url);
        return matches && resp.status() === 200;
      },
      { timeout }
    );
  }

  /**
   * Wait for element to appear then disappear (for notifications/toasts)
   * Replaces waitForTimeout after status messages
   */
  async waitForTransientElement(locator: Locator, appearTimeout: number = 10000, disappearTimeout: number = 5000): Promise<void> {
    await locator.waitFor({ state: 'visible', timeout: appearTimeout });
    await locator.waitFor({ state: 'hidden', timeout: disappearTimeout });
  }

  /**
   * Wait for DOM to be stable (no changes for a short period)
   * Use this when waiting for dynamic content to finish loading
   */
  async waitForDOMStable(timeout: number = 5000): Promise<void> {
    await this.page.waitForLoadState('domcontentloaded');
    // Wait for no DOM mutations for 200ms
    await this.page.evaluate(() => {
      return new Promise<void>(resolve => {
        let timer: number;
        const observer = new MutationObserver(() => {
          clearTimeout(timer);
          timer = window.setTimeout(() => {
            observer.disconnect();
            resolve();
          }, 200);
        });
        observer.observe(document.body, {
          childList: true,
          subtree: true,
          attributes: true
        });
        timer = window.setTimeout(() => {
          observer.disconnect();
          resolve();
        }, 200);
      });
    });
  }
 
}
