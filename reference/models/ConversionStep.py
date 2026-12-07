ConversionStep = TypedDict("ConversionStep", {
    "id": "ConversionStepId",
    "title": "str",
    "state": "ConversionStepState",
    "logs": "list[ConversionLog]",
})
