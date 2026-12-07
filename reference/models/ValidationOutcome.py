ValidationOutcome = TypedDict("ValidationOutcome", {
    "status": "ValidationStatus",
    "reasons": "list[str] | None",
    "stats": "dict[str, int] | None",
})
