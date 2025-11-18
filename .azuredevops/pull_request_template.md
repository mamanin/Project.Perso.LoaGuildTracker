# PR naming convention
Please use the following naming convention for your pull requests:

```
[emoji] [type]([scope]): [short description]
```

Where:
- `[emoji] [type]` is one of the following:
  - `✨ feat` for new features
  - `🐞 fix` for fixes
  - `🍒 pick` for picking changes from other branches
  - `♻️ refacto` for refactoring
  - `🧹 chore` for maintenance tasks
  - `🧪 test` for adding or updating tests
  - `📝 docs` for documentation changes
- `[scope]` is an optional component that specifies the area of the codebase affected
  - `api` for API-related changes
  - `client` for client-side changes
  - `bot` for bot-related changes
  - `infra` for infrastructure-related changes
  - `core` for mixed or general changes
- `[short description]` is a brief summary of the changes made in the pull request, it must be concise and descriptive.