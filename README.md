# Qsys
Qsys library for S#P and SIMPL

Note: Releases exclusively consist of compiled modules at the moment of their release. Within this repository, you can find exemplar programs situated in the SIMPL directory as well as the Q-Sys Designer File directory. Please bear in mind that these exemplary programs encompass the most up-to-date branch of compiled modules.

## Gitea latest module downloads

This repository includes a Gitea workflow at `.gitea/workflows/latest-modules-release.yml`.
On each push to `master`, it publishes a refreshed `latest-modules` release with two separate download assets:

- `BT_Modules_latest.zip`
- `BT_Modules_3-Series_latest.zip`

Required setup in Gitea repository settings:

- Add secret `GITEA_TOKEN` with permission to create/delete releases and upload release assets.
