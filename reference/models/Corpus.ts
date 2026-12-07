/** A collection of related documents. */
export interface Corpus {
  /** Corpus identity. */
  id: string
  /** Ordered documents. */
  documents: Document[]
  /** Descriptive properties. */
  metadata: Metadata
  /** Discovery metadata from corpus manifests. */
  descriptor: CorpusDescriptor
}
