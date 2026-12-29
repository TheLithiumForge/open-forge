/** Release channels that stay off until the maintainer has claimed their names. */
export type ReleaseSwitches = {
  /** Upload the unscoped npm package. The workflow turns it on when the repository variable PUBLISH_NPM_ALIAS is `true`. */
  readonly npmAlias: boolean;
  /** Prepare the PyPI wheels. The workflow turns it on when the repository variable PUBLISH_PYPI is `true`. */
  readonly pypi: boolean;
};

const isOn = "true";

export function releaseSwitches(environment: NodeJS.ProcessEnv): ReleaseSwitches {
  return { npmAlias: environment["RELEASE_NPM_ALIAS"] === isOn, pypi: environment["RELEASE_PYPI"] === isOn };
}
