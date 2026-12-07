class TextRange(BaseModel):
    "Unicode scalar range within a block's text."
    model_config = ConfigDict(extra="ignore")

    start: Annotated[
        int,
        Field(strict=True, ge=0, le=4294967295, description="Start offset, inclusive."),
    ]
    end: Annotated[
        int,
        Field(strict=True, ge=0, le=4294967295, description="End offset, exclusive."),
    ]
