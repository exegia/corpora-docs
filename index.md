# Get started (https://docs.exegia.co/)

<div className="guide-start">
<section>

## Choose a starting point [#choose-a-starting-point]

<Cards className="guide-routes">
  <Card href="/cli" title="CLI" description="Install the terminal tools and validate your first archive." />
  <Card href="/api" title="API" description="Send a request and inspect its response." />
  <Card href="/core" title="Core" description="Read passages, inspect nodes, and prepare a working draft." />
  <Card href="/graphql" title="GraphQL" description="Explore the schema and query a local gateway." />
  <Card href="/mcp-tools" title="MCP" description="Connect a client to checks, private reports, or docs search." />
  <Card href="/data" title="Data" description="Find schema, migration, and corpus storage responsibilities." />
</Cards>

[Read the backend project brief](/backend) for the repository map and the path from a local conversion to a saved corpus.

</section>
<section>

## Explore a corpus [#explore-a-corpus]

<div className="corpus-specimen">

<span className="specimen-file">tiny.corpus</span>

<Tabs items={["Passage", "Nodes", "Manifest"]}>
<Tab value="Passage">

Select a word to inspect its stored text.

<PassageInspector words={["In ", "the ", "gap ", "and ", "out."]} />

</Tab>
<Tab value="Nodes">

In section `Mini`, book node 6 spans word slots 1 through 5. Read its features in the [local CLI](/cli#show):

```bash
corpora show tiny.corpus --node 6 --json
```

</Tab>
<Tab value="Manifest">

```yaml
name: Tiny
version: "1.0"
format: corpus
```

</Tab>
</Tabs>

[Download the example archive](/fixtures/tiny.corpus)

</div>
</section>
</div>

[Send your first request](/api/getting-started) · [Browse the endpoint directory](/api/endpoints) · [Test and clean up](/core/qa-testing)
