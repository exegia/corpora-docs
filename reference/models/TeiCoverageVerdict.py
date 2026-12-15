class TeiCoverageVerdict(BaseModel):
    model_config = ConfigDict(extra="forbid", strict=True)

    schema_version: str
    passed: bool
    source_sha256: str
    findings: list[dict[str, Any]]
