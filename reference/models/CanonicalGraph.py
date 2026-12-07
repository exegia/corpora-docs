class CanonicalGraph(BaseModel):
    """One document's graph with exact legacy JSON field names."""

    model_config = ConfigDict(extra="forbid", populate_by_name=True)

    schema_version: str = Field(alias="schemaVersion")
    corpus: dict[str, Any] | None = None
    work: dict[str, Any]
    edition: dict[str, Any]
    source_asset: dict[str, Any] = Field(alias="sourceAsset")
    nodes: list[dict[str, Any]]
    fragments: list[dict[str, Any]]

    def to_wire(self) -> dict[str, Any]:
        """Return the graph.json shape, omitting an absent corpus."""
        return self.model_dump(by_alias=True, exclude_none=True)
