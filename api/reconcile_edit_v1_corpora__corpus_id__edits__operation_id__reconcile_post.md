# Reconcile Edit (https://docs.exegia.co/api/reconcile_edit_v1_corpora__corpus_id__edits__operation_id__reconcile_post)

Resolve an uncertain save, without sending another Hub write.

An unstaged save can be marked failed and retried with a new operation ID.
A staged save remains uncertain unless its published result can be verified.