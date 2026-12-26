# Initial Import (https://docs.exegia.co/api/initial_import_v1_corpora__corpus_id__imports_post)

Import a .corpus from a completed upload.

For an existing corpus include expected_sequence and expected_parent_sha from
the version being edited. A stale head conflicts. Omit both for the first import.
Use GET /imports/{operation_id} to check an uncertain result and POST
/edits/{operation_id}/reconcile to verify a streamed version save.

Upload the archive first with POST /v1/corpus-uploads (up to 200 MB). The server
runs Core's bounded preflight, then streams the stored archive unchanged to the
corpus's private repository as one file; it never unpacks or loads it. Full loads
run on the user's machine, and the upload stays `unverified` until one is reported
with POST /v1/corpus-uploads/{id}/verified. Use one operation UUID for identical
retries.