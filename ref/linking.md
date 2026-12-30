# Linking (https://docs.exegia.co/ref/linking)

The offline linking surface is `select`, `create`, `check`, `retrieve`, `plan_import` and `apply_import`, exported from [`corpora_ref.linking`](https://github.com/exegia/corpora-ref/blob/main/src/corpora_ref/linking.py). This page's runnable examples come from [`tests/test_linking.py`](https://github.com/exegia/corpora-ref/blob/main/tests/test_linking.py).

## Revision-pinned identity [#revision-pinned-identity]

In a CTS URN, the version part pins an immutable revision under the publishing policy in the [revision-pinning ADR](https://github.com/exegia/corpora-ref/blob/main/docs/revision-pinning.md). For example, the tests use `urn:cts:demo:group.work.ed1-1:` for one revision and `urn:cts:demo:group.work.ed1-2:` for another. “Work, edition, package and revision” are one URN, not four loose fields. A changed revision has a different identity.

`select` records one exact quote and its context as a locator in a named stream. Offsets are zero-based, half-open Unicode scalar positions. `create` verifies the selected endpoints against snapshots. `check` validates a serialized reference. `retrieve` returns selected text only if identity, stream, quote and context still match.

These are promises: verification never relocates a quote, never picks an ambiguous match, and never treats a changed revision as the same text. A stale link is a result to handle, not an error to route around.

The module docstring defines the CLI exit contract: stale selection, ambiguous quote or missing quote exits **1**; malformed input exits **2**.

## Check a reference [#check-a-reference]

This round trip is copied from `test_check_round_trips_and_preserves_the_id`. The test module provides `selected()`, `SNAPSHOT`, and the other fixtures.

```python
reference = create(
    source=selected(),
    target=Endpoint(urn=WORK_URN),
    source_snapshot=SNAPSHOT,
    creator="reader",
)
assert isinstance(reference, Reference)
checked = check(reference.to_json())
assert checked == reference
assert isinstance(checked, Reference)
assert checked.reference_id == reference.reference_id
```

## A stale selection [#a-stale-selection]

This case is copied from `test_retrieve_rejects_a_stale_revision_even_if_the_quote_survives`. The quote still exists, but the snapshot pins `STALE_URN`, so retrieval returns a typed `StaleSelection` result.

```python
stale = TextSnapshot(
    urn=STALE_URN, stream_id="body", text="Before. Linked words. After."
)
assert isinstance(retrieve(selected(), stale), StaleSelection)
```

## Plan and apply an import [#plan-and-apply-an-import]

The import plan mirrors corpora-data's `project_link_import_preview` and `project_link_import` rules. A batch has 1–10 items with unique reference IDs, and each pinned revision must exist in the catalog. Plan outcomes are `new`, `unchanged` or `conflict`. A plan is advisory and is recomputed at apply time. Any conflict refuses the whole import; apply is atomic.

The following lines are copied from `test_plan_marks_a_fresh_link_new` and `test_apply_imports_atomically_and_versions_from_one`. `imported()` and `catalog()` are the fixture helpers from that test file.

```python
reference = imported()
plan = plan_import(LinkRegistry(), (reference,), catalog=catalog())
assert [item.outcome for item in plan.items] == ["new"]

result = apply_import(
    LinkRegistry(),
    (reference,),
    catalog=catalog(),
    reason="initial import",
    agent_id="importer",
)
assert [item.outcome for item in result.items] == ["imported"]
assert result.registry.heads[0].version == 1
```

![Atomic import plan: refuse any conflict or apply the whole batch](/images/corpora-ref/import-plan.svg)