# Preview Reference Import (https://docs.exegia.co/api/preview_reference_import_v1_projects__project_id__references_import_preview_post)

Preview a JSON reference import without changing the destination project.

Unchanged compares endpoints and relationship, not source review history.
A plan is advisory: apply must repeat authorization and conflict checks.
Inaccessible projects or corpora return 404 for the entire plan.