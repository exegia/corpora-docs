class Doc4cfReport(BaseModel):
    model_config = ConfigDict(extra="forbid", strict=True)

    cache_key: str
    source_digest: str
    operation: str
    archive_base64: str
    validation_passed: bool | None
