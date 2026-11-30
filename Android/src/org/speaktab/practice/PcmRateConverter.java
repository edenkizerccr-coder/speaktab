package org.speaktab.practice;

import java.io.ByteArrayOutputStream;

/** Streaming box integration reduces capture formats without discarding time at block edges. */
public final class PcmRateConverter {
 private final int source,target;private int covered;private long sum;
 public PcmRateConverter(int source,int target){if(source<target||target<8000||source>192000)throw new IllegalArgumentException("Unsupported microphone rate.");this.source=source;this.target=target;}
 public byte[] convert(short[] pcm,int count){if(count<0||count>pcm.length)throw new IllegalArgumentException("Invalid microphone block.");ByteArrayOutputStream out=new ByteArrayOutputStream(count*2);
  for(int i=0;i<count;i++){int remaining=target;while(remaining>0){int portion=Math.min(remaining,source-covered);sum+=(long)pcm[i]*portion;covered+=portion;remaining-=portion;if(covered==source){int sample=(int)Math.round(sum/(double)source);out.write(sample&255);out.write((sample>>>8)&255);sum=0;covered=0;}}}return out.toByteArray();
 }
}
