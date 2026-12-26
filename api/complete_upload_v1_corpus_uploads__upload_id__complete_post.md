# Complete Upload (https://docs.exegia.co/api/complete_upload_v1_corpus_uploads__upload_id__complete_post)

Check the stored object against the declared size and SHA-256.

The object is streamed in chunks; it is never held in memory or on disk.
A mismatch rejects the upload and deletes the object.