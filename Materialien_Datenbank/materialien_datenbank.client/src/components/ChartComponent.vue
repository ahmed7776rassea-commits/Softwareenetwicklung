<template>
  <div ref="chartContainer"></div>
</template>

<script>
import * as d3 from 'd3';

export default {
  name: 'ChartComponent',
  props: ['data'],
  mounted() {
    this.renderChart();
  },
  methods: {
    renderChart() {
      const width = 700;
      const height = 400;
      const marginTop = 20;
      const marginRight = 10;
      const marginBottom = 40;
      const marginLeft = 50;

      const x = d3.scaleBand()
        .domain(this.data.map(d => d.lciaMethod_name))
        .range([marginLeft, width - marginRight])
        .padding(0.2);

      const y = d3.scaleLinear()
        .domain([0, d3.max(this.data, d => d.cF_EF31)])
        .range([height - marginBottom, marginTop]);

      const svg = d3.select(this.$refs.chartContainer)
        .append("svg")
        .attr("width", width)
        .attr("height", height)
        .attr("viewBox", [0, 0, width, height]);

      const tooltip = d3.select(this.$refs.chartContainer)
        .append("div")
        .attr("class", "tooltip")
        .style("position", "absolute")
        .style("visibility", "hidden")
        .style("background", "white")
        .style("border", "1px solid #ddd")
        .style("padding", "5px");

      svg.append("g")
        .attr("fill", "steelblue")
        .selectAll("rect")
        .data(this.data)
        .join("rect")
          .attr("x", d => x(d.lciaMethod_name))
          .attr("y", d => y(d.cF_EF31))
          .attr("height", d => y(0) - y(d.cF_EF31))
          .attr("width", x.bandwidth())
          .on("mouseover", (event, d) => {
            tooltip.style("visibility", "visible")
                   .text(`LCIA Method: ${d.lciaMethod_name}, CF: ${d.cF_EF31}`);
          })
          .on("mousemove", (event) => {
            tooltip.style("top", (event.pageY - 5) + "px")
                   .style("left", (event.pageX + 5) + "px");
          })
          .on("mouseout", () => {
            tooltip.style("visibility", "hidden");
          });

      svg.append("g")
        .attr("transform", `translate(0,${height - marginBottom})`)
        .call(d3.axisBottom(x));

      svg.append("g")
        .attr("transform", `translate(${marginLeft},0)`)
        .call(d3.axisLeft(y));
    }
  }
};
</script>

<style scoped>
.chart-container {
  width: 100%;
  height: 100%;
  display: flex;
  justify-content: center;
  align-items: center;
}
.tooltip {
  pointer-events: none;
}
</style>
