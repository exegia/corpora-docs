/// A collection of related documents.
public struct Corpus: Codable, Equatable, Sendable {
    /// Corpus identity.
    public var id: String
    /// Ordered documents.
    public var documents: [Document]
    /// Descriptive properties.
    public var metadata: Metadata
    /// Discovery metadata from corpus manifests.
    public var descriptor: CorpusDescriptor

    public init(id: String, documents: [Document], metadata: Metadata, descriptor: CorpusDescriptor) {
        self.id = id
        self.documents = documents
        self.metadata = metadata
        self.descriptor = descriptor
    }
}
