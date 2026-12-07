AnnotatedCorpus = TypedDict("AnnotatedCorpus", {
    "format_version": "str",
    "corpus": "Corpus",
    "annotations": "list[InlineAnnotation]",
})
