/// Corpus with an inline annotation layer.
public struct AnnotatedCorpus: Codable, Equatable, Sendable {
    /// Envelope version; supported version is ANNOTATED_CORPUS_VERSION.
    public var formatVersion: String
    /// Complete corpus tree.
    public var corpus: Corpus
    /// Inline layer including its original provenance.
    public var annotations: [InlineAnnotation]

    private enum CodingKeys: String, CodingKey {
        case formatVersion = "format_version"
        case corpus
        case annotations
    }

    public init(formatVersion: String, corpus: Corpus, annotations: [InlineAnnotation]) {
        self.formatVersion = formatVersion
        self.corpus = corpus
        self.annotations = annotations
    }
}
