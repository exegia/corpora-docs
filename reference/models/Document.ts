/** A single document within a corpus. */
export interface Document {
  /** Identity within its corpus. */
  id: string
  /** Optional display title. */
  title: string | null
  /** Ordered document content. */
  children: Node[]
  /** Descriptive properties. */
  metadata: Metadata
  /** Origin and transformations of this document. */
  provenance: Provenance[]
}
