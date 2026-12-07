/// A collection of related documents.
#[derive(Debug, Clone, PartialEq, serde::Serialize, serde::Deserialize)]
pub struct Corpus {
    /// Corpus identity.
    pub id: String,
    /// Ordered documents.
    pub documents: Vec<Document>,
    /// Descriptive properties.
    pub metadata: Metadata,
    /// Discovery metadata from corpus manifests.
    pub descriptor: CorpusDescriptor,
}
