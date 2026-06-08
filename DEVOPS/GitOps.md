# What is “version control”?

`pull vs fetch : The fundamental difference is that git pull downloads remote changes and immediately merges them into your current local branch, whereas git fetch only downloads those changes to your local database without altering your working file`

<img width="1024" height="1536" alt="GIT" src="https://github.com/user-attachments/assets/73ec9871-932e-49d1-b37a-1b1fd7aa20ec" />

Version control is a system that keeps history of changes to files (usually code) over time so you can:

See who changed what and when

Go back to an older version if something breaks

Safely collaborate with a team without overwriting each other’s work

This is also called source control or revision control; tools that do this are called Version Control Systems (VCS) or Source Code Management (SCM) tools


## What is Git?
Git is a
`distributed version control system (DVCS)`
.That means every developer has a full copy of the repository (including complete history) on their local machine, not just a shallow working copy.

## Git tracks changes as a series of snapshots (commits) and lets you branch, merge, and experiment very cheaply.

**Distributed**:No single “central server” is the only copy of truth; every clone is a full backup.

**Fast & scalable**:Designed to handle huge projects like the Linux kernel efficiently.

**Great branching/merging support**:Non‑linear development is a first‑class feature (feature branches, hotfix branches, etc.).

`Git was created in 2005 by Linus Torvalds (creator of Linux) after the Linux kernel team stopped using a proprietary tool called BitKeeper and needed a fast, distributed, open‑source system`

### Version control before Git
  
  `Before Git, there were mainly centralized systems and earlier file‑level tools.`

Some important ones:

- **SCCS (Source Code Control System) – 1970s** One of the earliest tools on Unix, gave basic version tracking per file.

- **RCS (Revision Control System) – 1980s**Tracked revisions per file and introduced basic branching/merging, but still file‑oriented and not ideal for large projects.
- **CVS (Concurrent Versions System) – late 1980s** Allowed multiple developers to work concurrently and commit to a central repository.
Had problems with large projects and could suffer from repository corruption.

### Other systems like Git (same generation)
Git is not the only distributed VCS, but it’s the most popular.

Other DVCS tools:

- **Mercurial (hg)** Also born around 2005 for similar reasons; simple CLI, also distributed.

- **Bazaar** Another DVCS, used historically by projects like Ubuntu


## OPS

### 1. git clone – copy repo from remote
What it does
Downloads the whole repository (code + history) from server to your machine.

Command

```bash
git clone https://github.com/username/repo-name.git
```

### 2. git status – see what’s going on
What it does
Shows:

Which files are untracked

Which files are modified but not staged

Which files are staged and ready to commit

Command

```bash
git status
```

You’ll run this all the time to know the current state.

### 3. git add – stage your changes
Git has 3 main areas: working directory → staging area → repository.

Stage one file

```bash
git add index.html
```

### 4. git commit – save a snapshot with a message
Simple one‑line message

```bash
git commit -m "Add authentication middleware"
```

### 5. git push – send commits to remote
Assuming you cloned the repo (so origin is already set) and you’re on main:

First push (set upstream) – if branch is new:

This fetches and merges remote changes into your local branch.
```bash
git push -u origin main
```

`git log – see commit history`


all together
```
git clone https://github.com/username/repo-name.git
cd repo-name

# Always good practice
git pull origin main

# Edit files...

git status                    # see what changed
git add .                     # stage changes
git commit -m "Implement user registration API"
git push                      # send to remote
```



## Cherry Pick
Cherry-pick = take one specific commit from another branch and apply the same change on your current branch, without merging the whole branch


`I only want that commit (for example, that bugfix), not all the other work on that branch `


### What is a branching strategy?
A branching strategy is just a set of rules that your team agrees on about:

Which branches exist (for example: main, develop, feature/*, release/*, hotfix/*)

### Common strategies (high level only):

**GitHub Flow**: Long‑lived main.
For every task: create feature-xyz from main → work → open PR → merge back into main.

**Git Flow:** main (production) + develop (integration) + feature, release, hotfix branches.
Heavier but good when you have formal release cycles.

**Trunk-based** (often in big tech): One main branch (main).
Very small, frequent commits; feature flags; short‑lived branches.


 ### What is a tag in Git?
 - A tag is a named pointer to a specific commit, usually used for marking versions like v1.0.0, v1.0.1, etc.
 - You can think of a tag as: “bookmark this exact commit as release X”.

 `git tag v1.0.0`

 ### 3. How to prevent anyone from committing directly to main?

` There are two levels: server‑side (GitHub/GitLab/Azure DevOps) and local Git hooks.`

- Use branch protection rules on main

- You can also block yourself from committing to main even before it reaches server.

Example: a simple pre-commit hook:
 `In your repo, open .git/hooks/pre-commit.`


