Corpus = TypedDict("Corpus", {
    "id": "str",
    "documents": "list[Document]",
    "metadata": "Metadata",
    "descriptor": "CorpusDescriptor",
})
