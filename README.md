# CIS262AD Course Repository

This is **your** repository for CIS262AD (C# Level II). You will do every lab in it, one folder per lab, all term. Your instructor can see it because you add them as a collaborator; nobody else can.

| Folder | What it is |
|---|---|
| `Lab01-ControlFlow/` | Lab 01: Control Structures Review |
| `.github/` | The automatic checks. You don't need to change anything here. |
| `CIS262AD.sln` | Open this in your editor to see every lab. |

## One-time setup (week 1)

- [ ] Make a free GitHub account (use a name you're comfortable showing an employer).
- [ ] On the course template page, click **Use this template → Create a new repository**.
- [ ] Owner: your account. Name: `cis262ad`. Visibility: **Private**. Click **Create repository**.
- [ ] In your new repo, go to **Settings → Collaborators → Add people** and add your instructor's GitHub account (posted in Canvas).
- [ ] Clone the repo to your computer (Visual Studio: **Clone a repository**; VS Code: **Clone Git Repository**; or `git clone <your repo URL>`).
- [ ] Open `CIS262AD.sln`, build it, and run the tests once. They should all **fail**. That's expected: you haven't written any code yet.

## Every lab (weekly checklist)

- [ ] Open the lab's folder and read its `README.md`.
- [ ] Write code in small steps. Run the tests on your computer as you go.
- [ ] **Commit** with a short message that says what you did (for example `A3 switch expression for discounts`).
- [ ] **Push.** On GitHub, open the **Actions** tab (or the ✅/❌ next to your latest commit) and look at the check named after the lab. Click it and open **Summary** to see which tests pass.
- [ ] Repeat until the lab's Part A checks are green and Part B is finished.
- [ ] **Tag** your final commit with the lab number and push the tag:
  ```
  git tag lab01
  git push origin lab01
  ```
- [ ] On GitHub, click **Commits**, click your tagged commit, and copy the page's URL. It looks like `https://github.com/<you>/cis262ad/commit/1a2b3c...`.
- [ ] Paste that URL into the Canvas assignment and submit.

**Only the check for the lab you're working on matters.** Checks for labs you haven't started yet will show red; ignore them.

**Commit often.** Your commit history is part of how your instructor sees your work develop. One giant commit at the end looks the same as code copied from somewhere else.

## Getting help

- Tests fail on GitHub but pass on your computer? Open the failed check and read the **Build** step first.
- Can't push (asked for a password)? GitHub needs a sign-in through your editor or a personal access token, not your account password. See the Week 1 Git setup page in Canvas.
