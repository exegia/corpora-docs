# Create Upload (https://docs.exegia.co/api/create_upload_v1_corpus_uploads_post)

Record an upload and return a signed URL for the client to PUT the archive to.

Archives of up to 200 MB are accepted (Core's limits: 1.5 GB unpacked, 3,000
files, 6,000,000 nodes). The URL accepts one upload; the record expires after
24 hours unless it is consumed.