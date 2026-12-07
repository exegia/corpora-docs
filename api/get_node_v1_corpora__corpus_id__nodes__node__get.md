# Get Node (https://docs.exegia.co/api/get_node_v1_corpora__corpus_id__nodes__node__get)

Read the corpus's current immutable version. Public corpora allow anonymous reads; private corpora require owner or superadmin access. A supplied token must have a live session. Backing Hugging Face storage remains private. Reads admitted before an access change may finish; responses are not cacheable.